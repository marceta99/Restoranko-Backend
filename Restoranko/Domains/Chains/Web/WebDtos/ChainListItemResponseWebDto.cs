using Restoranko.Domains.Chains.Domain.DomainModelDtos;

namespace Restoranko.Domains.Chains.Web.WebDtos;

public sealed record ChainListItemResponseWebDto(
    Guid Id,
    string Name,
    string? LogoUrl,
    string AdminEmail,
    ChainAdminAccountStatus AdminAccountStatus,
    int RestaurantCount);
