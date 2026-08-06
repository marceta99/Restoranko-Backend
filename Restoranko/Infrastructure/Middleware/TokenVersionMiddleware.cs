using System.Security.Claims;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.Middleware;

/// <summary>
/// Rejects requests bearing a valid JWT whose token_version claim no longer matches the user's
/// current TokenVersion in the database - the mechanism that invalidates old tokens (e.g. after a
/// password change) given we issue no refresh tokens and can't otherwise revoke a signed JWT.
/// </summary>
public class TokenVersionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IRepository<User> userRepository)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var tokenVersionClaim = context.User.FindFirst(CustomClaimTypes.TokenVersion)?.Value;

            if (!Guid.TryParse(userIdClaim, out var userId) || !int.TryParse(tokenVersionClaim, out var tokenVersion))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            var user = await userRepository.GetById(userId);
            if (user is null || user.TokenVersion != tokenVersion)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }
        }

        await next(context);
    }
}
