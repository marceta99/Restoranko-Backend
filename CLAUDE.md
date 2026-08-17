# Restoranko Backend

.NET 10 backend for the Restoranko restaurant procurement platform (multi-tenant SaaS; isolation
root is `RestaurantChain`, e.g. Pomodoro).

## Stack
- .NET 10 LTS, single project `Restoranko` (see Architecture below).
- EF Core 9.x + **Pomelo.EntityFrameworkCore.MySql 9.0.0** (pinned — Pomelo has no EF Core 10
  build yet; tracked upstream, bump when it ships) over MySQL.
- Swashbuckle for Swagger (`/swagger/index.html`), not the built-in `AddOpenApi`.
- Manual JWT (`JwtSecurityTokenHandler`, HMAC-SHA512) — **no refresh token**. BCrypt for hashing.
- Hosted on Railway; manual CD via GitHub Actions `deploy.yml` (`workflow_dispatch` only, no
  auto-deploy on push) → `railway up --service Backend`.

## Architecture

**Style:** package-by-feature hexagonal (ports & adapters) combined with **Domain-Driven Design**,
in a single assembly. Each `Domains/<Ctx>` folder is a DDD **bounded context** with its own
hexagon. Boundaries are held by **discipline + architecture tests** (NetArchTest), since one
assembly gives no compile-time dependency rule.

### DDD conventions
- Each `Domains/<Ctx>` is a bounded context using a consistent **ubiquitous language**
  (e.g. "SupplierOrder", "PriceChange", "ManagerType") — code, commits, and discussion all use
  those exact terms, not ad-hoc synonyms. The entity/enum definitions in code are the source of
  truth for this vocabulary once a domain exists.
- `Domain/Models` holds **entities** and **value objects**. An entity has identity (`Id`) and a
  lifecycle; a value object (e.g. `Address`, `PriceReminderSchedule`) is immutable and compared by
  value, with no `Id`.
- Entity `Id` is always `Guid`, generated via **`Guid.CreateVersion7()`** (never `Guid.NewGuid()`).
  V7 embeds a timestamp so IDs are roughly time-ordered, which keeps MySQL's clustered primary-key
  index append-mostly instead of fragmenting from fully-random inserts — same benefits as a plain
  `Guid` (client-side generation, no DB round-trip, globally unique) without the insert-performance
  downside of random v4 GUIDs as primary keys. Column type stays `char(36)`, no migration impact.
- Each bounded context has one or more **aggregate roots** — the entity that owns invariants and
  is the only entry point for changes to its cluster (e.g. `Order` is the aggregate root over its
  `SupplierOrder`/`OrderItem` children; nothing mutates an `OrderItem` except through `Order`).
- **Push logic into the models, as much as possible.** A model method should own any invariant or
  rule that only needs the object's *own* state (validation, state transitions, calculations) -
  e.g. `RestaurantUser.ActivateProfile(token, hash)` validates the token itself rather than
  trusting the caller. `Domain/Services` exists for what a model genuinely can't do alone:
  fetching/coordinating across repositories, calling other domains' services, sequencing steps -
  a thin orchestrator, not a second home for business rules. The question to ask: "does this only
  need data the object already holds?" → put it on the model. "Does this need to fetch, check
  against other data, or call out?" → that's orchestration, stays in the service. Example: "which
  supplier offers are visible right now" spans `Supplier` + ordering window + manager category and
  needs querying, so it's a domain service, not a method on one entity.
- Because of the above, **unit tests target `Domain/Models` almost exclusively** - a model has no
  I/O, so its rules are testable with zero mocking. `Domain/Services` being a thin orchestrator
  usually doesn't need its own unit tests; if it gets tested at all, that's through
  integration/endpoint tests instead.
- Domains **can** reference other domains' `Domain/Models` directly (e.g. `Restaurant.ChainId` is
  a real EF foreign key to `RestaurantChain`), and a domain's `Domain/Services` can call another
  domain's services directly. Bounded contexts organize the code, but they don't have to be
  strictly isolated behind `Ports/Input` — this is one database, one deployable, one team.
- **Navigation properties on models (changed direction — applies going forward, not retroactive).**
  Earlier in the project every relationship was a scalar id only (e.g. `SupplierProduct.SupplierId`),
  and combining related entities meant a domain service batch-fetching by id list (fetch the ids,
  then a second `WHERE Id IN (...)` query, then combine in a `Domain/Mappers` function) — two or
  three round trips for what's really one join. From now on, an entity that references another
  entity also exposes a real EF navigation property to it (e.g. `SupplierProduct.Supplier`,
  `SupplierProduct.Product`), configured with `HasOne(x => x.Supplier).WithMany()` in the entity's
  `<Entity>DbConfiguration`, alongside the existing scalar id property (kept — still useful for
  cheap comparisons and as the actual FK column). This is not applied retroactively to every
  existing model in one pass; instead, every model touched from now on (new work, or an existing
  model edited for another reason) picks up navigation properties for its foreign keys as part of
  that change.
- **Custom repositories for domains that need to query navigation properties eagerly.** The
  generic `IRepository<T>`/`Repository<T>` stays as-is (no `Include` support) — it's still the
  right fit for every domain that doesn't need one. A domain that does need to eager-load a
  navigation property (e.g. `Pricing` wanting `PriceChange`s with their `SupplierProduct` already
  joined) gets its own repository instead: an interface `I<Entity>Repository : IRepository<Entity>`
  in that domain's `Ports/Output`, adding only the extra query methods it actually needs (e.g.
  `GetAllForSupplierProductWithDetails(Guid supplierProductId)`), implemented by
  `<Entity>Repository : Repository<Entity>, I<Entity>Repository` in that domain's `Adapters/Output`,
  using `.Include()`/`.ThenInclude()` internally. Registered in
  `PersistenceServiceCollectionExtensions.AddPersistence()` alongside the generic
  `IRepository<>`/`Repository<>` registration, as its own explicit
  `services.AddScoped<IPriceChangeRepository, PriceChangeRepository>()`-style line. A domain's
  `Domain/Services` depends on the generic `IRepository<T>` by default and only swaps to its own
  `I<Entity>Repository` once it actually needs one of the extra methods.
- **One service per domain.** If a domain would need two clearly distinct *business* concerns
  (e.g. auth vs. sending email), that's a signal to split it into two bounded contexts, not stack
  unrelated concerns under one domain. Example: `Auth` owns login/tokens, kept separate from
  `User` (user data/profile concerns) even though `Auth` references `User`'s `Domain/Models`
  directly to build tokens.
- This does **not** mean a domain's `Domain/Services` orchestrator can't depend on a
  `Ports/Output`/`Adapters/Output` adapter that wraps a third-party library — that's normal
  hexagonal layering, not "two services." Example: `Auth`'s `Domain/Services/AuthService`
  (the one orchestrator - implements `Login`, will grow with future auth use-cases) depends on
  `ITokenGenerationOutputAdapter`/`TokenGenerationOutputAdapter` (`Ports/Output`/`Adapters/Output`),
  which wraps the JWT and BCrypt libraries. The architecture-test rule only forbids `Domain/*`
  from touching `Microsoft.AspNetCore`, `Microsoft.EntityFrameworkCore`, or `Adapters/*` directly -
  it says nothing about general third-party libraries, which is exactly what an output adapter is
  for.

```
Restoranko/
  Program.cs
  Domains/           one folder per bounded context (Auth, User, Chains, Restaurants,
                     Suppliers, Products, Pricing, Ordering, Messaging, Scheduling)
  Shared/            shared kernel — Result/Error, base types (pure: NO I/O, no framework)
  Infrastructure/    technical cross-cutting concerns
    Persistence/     RestorankoDbContext, EF conventions, Migrations/, IRepository<T>/
                     Repository<T>, IUnitOfWork/UnitOfWork - interface + implementation
                     co-located here (not in Shared/), since they're EF-shaped by nature
    DIExtensions/    DI registration extensions (AddSettings, AddOutputAdapters,
                     AddDomainServices, AddInfrastructureDomains, etc.)
    Settings/        options classes only (TokenSettings, EmailSettings, ClientSettings,
                     CloudinarySettings, ...) - separate from DIExtensions/ so "the DI
                     registration code" and "the options shapes" don't mix in one folder
    Middleware/      global exception handler, request logging
    Web/             ASP.NET Core-specific helpers shared across controllers (e.g.
                     ErrorExtensions.ToErrorResponse) - things that need Microsoft.AspNetCore
                     and so can't live in Shared/, but aren't domain-specific either
    InfrastructureDomains/  infrastructure domains — see "Infrastructure Domains" below
    BackgroundJobs/  Hangfire wiring (dashboard auth filter, recurring job registration) -
                     named `BackgroundJobs`, not `Hangfire`, specifically to avoid the same
                     namespace-collision gotcha as `Domains.User` (see "Known gotchas") since
                     the Hangfire NuGet package's own root namespace is `Hangfire`
    (future)         Metrics/ · Analytics/ · ...
```

> `Shared` = pure kernel (no dependencies). `Infrastructure` = framework/technical plumbing.
> The grouping folder is `Domains/`; each domain still has an inner `Domain/` layer
> (`Domains/User/Domain/`) — repetitive but unambiguous.

### Infrastructure Domains
A third-party integration used by **more than one bounded context** (or likely to be) doesn't
belong under `Domains/<BusinessCtx>/` — it lives under `Infrastructure/InfrastructureDomains/<Provider>/`
instead. Example: image upload (Cloudinary) is needed by Chains today and will be needed by other
domains later (restaurant/product photos, etc.) — it's a platform-wide technical capability, not a
Chains concern.

Infrastructure domains **do not** follow the full hexagonal `Ports/Adapters/Domain` split — that's
overkill when the whole "domain" already *is* an adapter around one external SDK. Instead, each
gets a flat folder `Infrastructure/InfrastructureDomains/<Provider>/` containing:
- an interface named after the **capability**, not the provider (e.g. `IStorageService`, not
  `ICloudinaryService`) — this is what makes swapping providers later cheap: moving off Cloudinary
  means adding a new implementation of `IStorageService`, not touching every caller
- **one service** implementing that interface (e.g. `SmsSendingService` implementing
  `ISmsSendingService`) — same "one service per domain" rule business domains follow (see above).
  When the domain is simple enough that the service *is* the provider call with nothing to
  orchestrate (e.g. `EmailSendingService` calling `SmtpClient` directly), the service and the
  provider logic can be the same class - don't force a split that has nothing to separate.
- when there's real third-party SDK logic worth separating from the service (retries, mapping
  provider-specific results, or just keeping the SDK usage swappable independent of the
  capability's own logic), that logic goes behind its own output adapter instead of living in the
  service - an interface `I<Provider>OutputAdapter` + implementation `<Provider>OutputAdapter` in
  an `Output/` subfolder (e.g. `Sms/Output/ITwilioOutputAdapter.cs`/`TwilioOutputAdapter.cs`), with
  the service depending on it. Same shape business domains already use (e.g. `AuthService`
  depending on `ITokenGenerationOutputAdapter`) - a service depending on an adapter that wraps a
  third-party library is normal hexagonal layering, not "two services."
- its own small error catalog if it needs one (e.g. `StorageErrorCodes`/`StorageErrors`), same
  convention as business-domain error catalogs

The capability service is registered via its own `AddInfrastructureDomains()` extension —
separate from `AddDomainServices()`, which is for business-domain services only. Its output
adapter (if it has one) is registered separately, in `AddOutputAdapters()` — see "Output adapter
registration" below.

`Infrastructure/InfrastructureDomains/Cloudinary/` (`IStorageService`/`CloudinaryService`) is the
first infrastructure domain. `Infrastructure/InfrastructureDomains/Sms/`
(`ISmsSendingService`/`SmsSendingService` depending on `Output/ITwilioOutputAdapter`/
`TwilioOutputAdapter`) is the first to split its service from its output adapter — not applied
retroactively to `Email`/`Cloudinary` unless they're touched again for another reason.

### Anatomy of a domain
```
Domains/<Ctx>/
  Adapters/
    Input/   driving adapters — Controllers only
    Output/  driven adapters — EF repositories, external clients (Twilio, SMTP);
             each implements an interface from Ports/Output. EF configs are named
             `<Entity>DbConfiguration` (e.g. `RestaurantChainDbConfiguration`).
  Ports/
    Input/   use-case interfaces the domain exposes (implemented by Domain/Services) -
             signatures are expressed only in DomainModelDtos/entities/scalars, never
             in WebDtos
    Output/  interfaces the domain needs from outside (repositories, messaging)
  Domain/
    Models/           entities & value objects — pure, no EF/ASP.NET types
    Exceptions/       domain-specific exceptions
    Errors/           this domain's error catalog, two files (see "Error handling" below):
                      `<Domain>ErrorCodes.cs` + `<Domain>Errors.cs` (e.g. `OrderErrorCodes.cs`,
                      `OrderErrors.cs`) - only exists when the domain has custom errors
    Services/         application/domain services: implement Ports/Input, depend on
                      Ports/Output, orchestrate Models
    DomainModelDtos/  the only DTO-shaped types Domain/Services and Ports/Input know
                      about - one per use-case input/output, `sealed record`s named
                      `<UseCase>ModelDto` (e.g. `CreateChainModelDto`,
                      `ChainListItemModelDto`). Services never see a WebDto.
    Mappers/          optional - only exists when a service's entity(-ies) -> ModelDto
                      step is real combining logic (not a trivial 1:1 copy), e.g.
                      computing `ChainAdminAccountStatus` from an admin's
                      `IsProfileActivated`, or joining a manager's assignments to
                      restaurant names. Unlike Web/Mappers/, this is a single file,
                      one class, named `<Domain>DomainModelMapper` (e.g.
                      `ChainDomainModelMapper`) - no Request/Response split, since
                      this direction is always "entities in, ModelDto out."
  Web/       controller-facing layer — the only place WebDto <-> DomainModelDto
             translation happens
    WebDtos/   HTTP request/response shapes, as `sealed record`s named
               `<UseCase>RequestWebDto`/`<UseCase>ResponseWebDto` (e.g.
               `CreateChainRequestWebDto`, `ChainListItemResponseWebDto`) - one file
               per DTO
    Mappers/   mapping extension methods, split by direction into two files:
               `<Domain>RequestMapperExtensions.cs` (`<X>RequestWebDto` →
               `<X>ModelDto`, e.g. `createChainRequestWebDto.ToCreateChainModelDto()`)
               and `<Domain>ResponseMapperExtensions.cs` (`<X>ModelDto` →
               `<X>ResponseWebDto`, e.g.
               `chainListItemModelDto.ToChainListItemResponseWebDto()`) - one
               extension method per DTO in the relevant file. Only add the file for
               the direction actually needed; don't create an empty placeholder for
               the other.
```
Flow of a request: `Controller (Adapters/Input)` maps a `WebDtos/` request to a
`DomainModelDtos/` type via `Web/Mappers/`, calls `Ports/Input`, `Domain/Services`
orchestrates `Models` and returns a `DomainModelDtos/` type, the controller maps that back
to a `WebDtos/` response type via `Web/Mappers/`. Neither `Domain/Services` nor `Ports/*`
ever import from `Web/`.

**Why the split**: keeps `Domain/Services` free of any HTTP-shaped concern (JSON naming,
what a client happened to send, multipart form quirks) - a service's public contract is
defined purely in terms of the domain's own `DomainModelDtos`, entities, and scalars. `Web/`
is where "how the outside world talks to this domain over HTTP" lives, entirely separate
from "what this domain's use-cases actually need." This **supersedes** the earlier rule that
let `Domain/Services` construct and return a response-shaped DTO directly when it matched
1:1 - every service use-case now has its own `DomainModelDtos/` type and a mapper at the
`Web/` boundary, even for the simplest 1:1 cases. A mapper at that boundary is no longer
optional/"only when there's real transformation" - it's mandatory infrastructure for every
use-case, since it's also where `WebDto <-> ModelDto` translation is required to happen at
all.

Scalars that come from route/auth context rather than the request body - the caller's
`userId` (from the JWT), a resource `id` (from the route) - are **not** wrapped into a
`DomainModelDto`; they stay ordinary method parameters alongside it, e.g.
`Task<Result<RestaurantModelDto>> CreateRestaurant(Guid userId, CreateRestaurantModelDto request)`.
A use-case with no request body (e.g. `ListRestaurants(Guid userId)`) only gets a return-side
`DomainModelDto`, no input one. Likewise, a use-case that returns one bare scalar (e.g.
`AuthService.Login` returning just the access token as `Result<string>`) doesn't get a
one-field wrapper `DomainModelDto` either - there's no real shape to separate from a WebDto
in that case, so the controller constructs the `ResponseWebDto` directly from the scalar.

**Don't create a `DomainModelDto` just to have one.** The mandate above is "every use-case gets
a `Web/` boundary mapper" - it is not "every service method needs its own wrapper type." Before
adding one, check whether the inputs can already be expressed as plain method parameters using
types the domain already owns (scalars, enums, existing value objects like
`PriceReminderSchedule`) - if so, use those directly instead of bundling them into a new record
that exists only to be unwrapped one line later. A `DomainModelDto` earns its place when a
service genuinely can't take the inputs any other way - e.g. `CreateSupplierModelDto` bundles a
list of `CreateSalesRepresentativeModelDto` alongside the supplier's own fields, and neither the
`Supplier` nor `SalesRepresentative` entities can be constructed by the caller in the first place
(their real constructors need `chainId`/`supplierId`, which only the service resolves - a
`Supplier` domain object literally cannot exist yet at the point the controller would need to
build one). When nothing forces a wrapper, don't add one - it's noise, not structure.

### Dependency rules (enforced by architecture tests)
1. `Domain/*` must not reference `Adapters/*`, ASP.NET Core, or EF Core types.
2. `Ports/*` are interfaces only.
3. `Adapters/Input` depends on `Ports/Input`; `Adapters/Output` implements `Ports/Output`.
4. `Shared/` has no I/O and no framework dependencies.
5. `Domain/*` and `Ports/*` must not reference `Web/*` - a `DomainModelDto` never becomes a
   WebDto by accident, translation only happens inside `Web/Mappers/`. (Not yet backed by its
   own NetArchTest rule - add one once the domain-by-domain DTO-split migration is further along.)

### Pragmatic exceptions
- **One shared `RestorankoDbContext`** (`Infrastructure/Persistence/`) over a single MySQL
  database. Each domain's `Adapters/Output` repository uses it; per-domain
  `IEntityTypeConfiguration<T>` (named `<Entity>DbConfiguration`) keeps mappings local.
  Deliberate coupling accepted for a modular monolith on one DB.

### Error handling
Two layers: expected/domain failures are returned as values via `Shared/Result` +
`Shared/Error` (which carries an `ErrorType`: Validation/NotFound/Conflict/Unauthorized/
Forbidden/Unexpected) instead of throwing; unexpected failures are actual exceptions, caught
once centrally by `Infrastructure/Middleware/GlobalExceptionHandlerMiddleware`. Controllers
translate a failed `Result` to the right HTTP status via `Error.Type` — this mapping lands with
the first real controller (Auth domain's login endpoint), not before.

**Error codes**: never write a raw code/message string at a call site (mirrors Kumadio's
`ErrorCodes`/`DomainErrors` split). Each domain that needs custom errors gets its own
`Domain/Errors/` folder (sibling to `Models/`/`Exceptions/`/`Services/`), holding two files:
- `<Domain>ErrorCodes.cs` — flat `public const string` values, `SCREAMING_SNAKE_CASE`
  (e.g. `AuthErrorCodes.InvalidCredentials = "INVALID_CREDENTIALS"`).
- `<Domain>Errors.cs` — a static class of ready-made `Error`-returning properties, each pairing a
  code with its message via the existing `Error.Validation`/`NotFound`/etc. factories
  (e.g. `AuthErrors.InvalidCredentials => Error.Unauthorized(AuthErrorCodes.InvalidCredentials,
  "Invalid email or password.")`).

This applies going forward, not retroactively — existing domains whose error files still sit
directly under `Domain/` (not yet moved into `Domain/Errors/`) stay as-is unless touched again for
another reason.

A `Domain/Services` call site then just does `return AuthErrors.InvalidCredentials;` — no strings,
no factory call, at the call site. Code and message are coupled in exactly one place per error.

## Conventions

**Commits**: `[Domain] message`, e.g. `[User] Added user roles in jwt token`. Backend commits are
small, single-logical-change (easy to review); the client repo (RestorankoClient) allows
page-sized commits instead.

**Workflow**: implement → user reviews → user commits, or tells Claude to commit → next unit.
**Claude never pushes** — the user always pushes. Trunk-based development, everything on `main`.

**Verification**: prefer proving things live (run the app, hit the endpoint, build the Docker
image and curl it) over trusting that code compiles. Clean up any throwaway test code
(temporary endpoints, test containers/images) after verifying.

**Local secrets**: never commit a real secret value, including "throwaway" dev-only ones —
`appsettings.Development.json` keeps empty placeholders for every secret key (`Jwt:Secret`,
`Email:Password`, `Cloudinary:ApiSecret`, etc.), same as `appsettings.json` does for prod. Real
local values live in **.NET User Secrets** instead (`dotnet user-secrets set "Section:Key"
"value"`, run from `Restoranko/`) — stored outside the repo entirely, in the user's profile
folder, keyed by the `<UserSecretsId>` GUID in `Restoranko.csproj` (that GUID itself is just an
identifier, safe to commit). ASP.NET Core loads User Secrets automatically in `Development` with
higher precedence than `appsettings.*.json`, so `IOptions<T>` binding needs zero code changes.
Prod secrets stay exactly as they already are — Railway environment variables, never in git.

**Comments**: write code that's self-explanatory by default — clear names, small focused
methods — rather than leaning on comments to explain what it does. Only add a comment when the
code genuinely can't speak for itself: a non-obvious edge case, a "why" that isn't visible from
the code alone (e.g. why a check exists, why an order matters), or a gotcha future-you would
otherwise trip over. Don't restate what the next line already says.

**Lambda variable names**: always name lambda parameters fully — `u => u.Email == email` is banned,
write `user => user.Email == email`. Never `u`, `x`, or other single-letter/abbreviated names, no
matter how short the lambda body is or how "obvious" the type seems.

**`Result`/`Result<T>` variable names**: never name one generically `result` — name it after what
it represents, e.g. `var chainDetails = await chainService.GetChainDetails(id);`, `var
currentUser = await userService.GetCurrentUser(userId);`, `var accessToken = await
authService.Login(...);`. You'll still call `.IsSuccess`/`.Value`/`.Error` on it, but the name at
the call site should read as "the thing this represents," not "a generic wrapper." Exception:
fully generic infrastructure code where the type parameter has no fixed business meaning (e.g.
`UnitOfWork.ExecuteInTransaction<T>`'s internal `result` — `T` could be anything, so there's no
more specific name available).

**`DomainModelDto` parameter names**: never name a service method's `DomainModelDto` parameter
`request` — that's a Web-layer/HTTP term (a "request" is something a controller receives), and
`Domain/Services` shouldn't borrow it. Name it after what it represents instead, e.g.
`CreateSalesRepresentative(Guid userId, Guid supplierId, CreateSalesRepresentativeModelDto
newSalesRepresentative)`. `Web/` mappers and controllers still call their own parameter `request`
freely - it genuinely is one there. Same spirit as the `Result` naming rule above: the name
should read as "the thing this represents" at its own layer, not a generic/borrowed label.

**Domain service registration**: every domain service interface/implementation pair is registered
in one place — `Infrastructure/DIExtensions/DomainServiceCollectionExtensions.AddDomainServices()`
— one `services.AddScoped<IX, X>()` line per service, growing as domains add services. `Program.cs`
just calls `AddDomainServices()` once (settings/options binding is separate — see
`SettingsServiceCollectionExtensions.AddSettings()`); it never grows a line per new domain service.
Infrastructure domains (see "Infrastructure Domains" above) register the same way, but through
their own `InfrastructureDomainServiceCollectionExtensions.AddInfrastructureDomains()` — kept
separate since they're a different kind of thing from business-domain services.

**Output adapter registration**: every `I<X>OutputAdapter`/`<X>OutputAdapter` pair — whether it
belongs to a business domain (e.g. `ITokenGenerationOutputAdapter`) or an infrastructure domain
(e.g. `ITwilioOutputAdapter`) — is registered in its own
`Infrastructure/DIExtensions/OutputAdapterServiceCollectionExtensions.AddOutputAdapters()`, not
alongside the service that depends on it. `Program.cs` calls `AddOutputAdapters()` before
`AddInfrastructureDomains()`/`AddDomainServices()`, since services depend on adapters, not the
other way round.

**Migrations**: always generate via the EF Core CLI —
`dotnet ef migrations add <Name> --output-dir Infrastructure/Persistence/Migrations` — never
hand-write a migration file. The command diffs the current model against
`RestorankoDbContextModelSnapshot.cs`, which must stay machine-generated and in sync for future
migrations to compute correctly.

**Test naming**: `MethodOrSubject_Should_ExpectedBehavior[_When_Condition]` — e.g.
`Place_Should_SetStatusToPlaced_When_OrderIsDraft` for a unit test, or
`Domain_Should_Not_Reference_EntityFrameworkCore` for an architecture test (the `_When_` clause is
optional — omit it when the rule is an unconditional invariant, not a conditional behavior).
Applies to both `Restoranko.ArchitectureTests` and any future domain unit test project.

## Known gotchas
- Railway injects `PORT` at runtime; the Dockerfile entrypoint reads it
  (`--urls http://+:${PORT}`, default 8080 locally) — don't hardcode a port.
- `Domains/User` collides with the `User` type: any file whose own namespace shares a common
  ancestor with `Restoranko.Domains.User` — i.e. any file under `Restoranko.Domains.*` (Pricing,
  Suppliers, Products, ...) — will hit CS0118 ("'User' is a namespace but is used like a type") if
  it does `using Restoranko.Domains.User.Domain.Models;` and then references the bare `User` type.
  This is because C#'s unqualified-name lookup walks up through enclosing namespaces, and at the
  `Restoranko.Domains` level it finds the sibling namespace `Domains.User` as a candidate too. Only
  files entirely outside `Restoranko.Domains.*` (e.g. `Infrastructure/Persistence`) are unaffected.
  Fix: alias it — `using UserEntity = Restoranko.Domains.User.Domain.Models.User;` — everywhere a
  domain other than `User` itself needs to reference the type.
- EF Core constructor binding only works for scalar properties. An entity with an owned-type
  (value object) property — e.g. `Restaurant.Address` — needs a `private` parameterless
  constructor, or `dotnet ef migrations add` fails with "Cannot bind ... in constructor". An
  entity with only scalar properties (e.g. `RestaurantChain`, `User`) doesn't need one.
- Constructor binding also requires the constructor parameter's type to *exactly* match the
  property's type — a required `Guid` constructor param feeding a nullable `Guid?` property (e.g.
  `OrderItem.SupplierProductId`, nullable to support `DeleteBehavior.SetNull`) fails the same way
  ("Cannot bind ... in constructor") even though the name matches. Same fix: a `private`
  parameterless constructor.
- Don't default to `= null!;` on entity properties. It's only needed when a `private` parameterless
  constructor is required (either gotcha above) — that constructor leaves properties unset, so the
  compiler can't prove them non-null and `TreatWarningsAsErrors` turns that into a real build
  failure (CS8618). An entity whose only constructor is the real one (no parameterless
  constructor) never needs `= null!;` — the compiler can already prove every property gets set.
- Never pass the same owned-type (value object) instance to two different properties on one
  entity (e.g. `new Restaurant(chainId, name, address, address)` reusing one `Address` for both
  `Address` and `DeliveryAddress`). EF Core's owned-entity tracking requires each instance to
  belong to exactly one owner slot — reusing one throws "Cannot save instance of ... because it
  is an owned entity without any reference to its owner" on `SaveChangesAsync`. Always construct a
  separate instance per property, even with identical values.
- `dotnet ef migrations add --output-dir` takes whatever path string you give it — a typo (e.g.
  `Persistance` instead of `Persistence`, or `Migration` instead of `Migrations`) silently creates
  a new, wrongly-named folder alongside the real one instead of erroring. A folder literally named
  `Migration` (singular) is especially bad: it collides with the EF Core base class `Migration`
  that every migration file inherits from, breaking the *entire* build (CS0118 on every migration
  file, not just the new one), not just that one file. Double-check the path before running it.
- To undo a wrongly-placed migration, always use `dotnet ef migrations remove` — never just delete
  the files manually. `migrations remove` also reverts `RestorankoDbContextModelSnapshot.cs` back
  to its prior state; a manual `rm` leaves the snapshot already updated, so the *next*
  `migrations add` sees no model diff and silently generates an empty migration (builds fine,
  applies fine, but the table never actually gets created).
- Moving an entity class to a different domain's namespace (e.g. extracting `SupplierProduct` out
  of `Domains/Products` into its own `Domains/SupplierProducts`) changes the CLR full name EF
  Core's migrations differ uses to key that entity in `RestorankoDbContextModelSnapshot.cs`. Always
  run `dotnet ef migrations add <Name>` right after a move like this and actually read the
  generated migration before applying it: as long as the entity still pins the same table via
  `.ToTable("...")` with the same columns/keys/indexes, the differ compares by table identity and
  the migration should come out empty (or close to it) - a `DropTable`/`CreateTable` pair on that
  table would mean something about the move broke the mapping and needs fixing, not applying.
