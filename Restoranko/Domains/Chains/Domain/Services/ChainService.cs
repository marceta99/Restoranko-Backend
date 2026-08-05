using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Domain.Services;

public sealed class ChainService(
    IRepository<RestaurantChain> chainRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantChainAdmin> chainAdminRepository) : IChainService
{
    public async Task<IReadOnlyList<ChainListItemResponseDto>> ListChains()
    {
        var chains = await chainRepository.GetAll();

        var result = new List<ChainListItemResponseDto>();
        foreach (var chain in chains)
        {
            var restaurantCount = (await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == chain.Id)).Count;
            var admin = await chainAdminRepository.GetFirstWhere(chainAdmin => chainAdmin.ChainId == chain.Id);
            var adminAccountStatus = admin is { IsProfileActivated: true }
                ? ChainAdminAccountStatus.Active
                : ChainAdminAccountStatus.Pending;

            result.Add(new ChainListItemResponseDto(
                chain.Id, chain.Name, chain.LogoUrl, admin?.Email ?? string.Empty, adminAccountStatus, restaurantCount));
        }

        return result;
    }
}
