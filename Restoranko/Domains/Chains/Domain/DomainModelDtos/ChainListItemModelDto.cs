namespace Restoranko.Domains.Chains.Domain.DomainModelDtos;

public sealed record ChainListItemModelDto(
    Guid Id,
    string Name,
    string? LogoUrl,
    string AdminEmail,
    ChainAdminAccountStatus AdminAccountStatus,
    int RestaurantCount);
