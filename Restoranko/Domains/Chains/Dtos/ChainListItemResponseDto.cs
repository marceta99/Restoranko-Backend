namespace Restoranko.Domains.Chains.Dtos;

public sealed record ChainListItemResponseDto(
    Guid Id,
    string Name,
    string? LogoUrl,
    string AdminEmail,
    ChainAdminAccountStatus AdminAccountStatus,
    int RestaurantCount);
