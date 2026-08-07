using Restoranko.Domains.Chains.Domain.DomainModelDtos;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Chains.Domain.Mappers;

public static class ChainResponseMapperExtensions
{
    public static ChainListItemModelDto ToChainListItemModelDto(
        this RestaurantChain chain, RestaurantChainAdmin? admin, int restaurantCount)
    {
        var adminAccountStatus = admin is { IsProfileActivated: true }
            ? ChainAdminAccountStatus.Active
            : ChainAdminAccountStatus.Pending;

        return new ChainListItemModelDto(
            chain.Id, chain.Name, chain.LogoUrl, admin?.Email ?? string.Empty, adminAccountStatus, restaurantCount);
    }
}
