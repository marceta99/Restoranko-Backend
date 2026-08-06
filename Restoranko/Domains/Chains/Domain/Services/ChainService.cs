using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.Chains.Mappers;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Chains.Domain.Services;

public sealed class ChainService(
    IRepository<RestaurantChain> chainRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantChainAdmin> chainAdminRepository,
    IRepository<UserEntity> userRepository,
    IAuthService authService) : IChainService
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

    public async Task<Result<ChainListItemResponseDto>> CreateChain(string name, string? logoUrl, string adminEmail)
    {
        var adminEmailTaken = await userRepository.Any(user => user.Email == adminEmail);
        if (adminEmailTaken)
        {
            return ChainErrors.AdminEmailAlreadyExists;
        }

        var chain = new RestaurantChain(name, logoUrl);
        await chainRepository.Add(chain);

        var placeholderPasswordHash = authService.GeneratePlaceholderPasswordHash();
        var admin = new RestaurantChainAdmin(adminEmail, placeholderPasswordHash, string.Empty, chain.Id);
        await chainAdminRepository.Add(admin);

        await chainRepository.SaveChanges();

        await authService.InviteUser(admin, chain.Name);

        return chain.ToChainListItemResponseDto(admin, restaurantCount: 0);
    }

    private async Task<ChainListItemResponseDto> BuildChainListItemResponseDto(RestaurantChain chain)
    {
        var restaurantCount = (await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == chain.Id)).Count;
        var admin = await chainAdminRepository.GetFirstWhere(chainAdmin => chainAdmin.ChainId == chain.Id);

        return chain.ToChainListItemResponseDto(admin, restaurantCount);
    }
}
