using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.Chains.Mappers;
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
            result.Add(await BuildChainListItemResponseDto(chain));
        }

        return result;
    }

    public async Task<Result<ChainListItemResponseDto>> GetChainDetails(Guid chainId)
    {
        var chain = await chainRepository.GetById(chainId);
        if (chain is null)
        {
            return ChainErrors.ChainNotFound;
        }

        return await BuildChainListItemResponseDto(chain);
    }

    private async Task<ChainListItemResponseDto> BuildChainListItemResponseDto(RestaurantChain chain)
    {
        var restaurantCount = (await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == chain.Id)).Count;
        var admin = await chainAdminRepository.GetFirstWhere(chainAdmin => chainAdmin.ChainId == chain.Id);

        return chain.ToChainListItemResponseDto(admin, restaurantCount);
    }
}
