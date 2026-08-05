using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Chains.Mappers;

public static class ChainResponseMapperExtensions
{
    public static ChainListItemResponseDto ToChainListItemResponseDto(
        this RestaurantChain chain, RestaurantChainAdmin? admin, int restaurantCount)
    {
        var adminAccountStatus = admin is { IsProfileActivated: true }
            ? ChainAdminAccountStatus.Active
            : ChainAdminAccountStatus.Pending;

        return new ChainListItemResponseDto(
            chain.Id, chain.Name, chain.LogoUrl, admin?.Email ?? string.Empty, adminAccountStatus, restaurantCount);
    }
}
