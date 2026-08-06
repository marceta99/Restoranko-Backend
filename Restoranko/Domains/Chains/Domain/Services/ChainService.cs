using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.Chains.Mappers;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Chains.Domain.Services;

public sealed class ChainService(
    IRepository<RestaurantChain> chainRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantChainAdmin> chainAdminRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<UserEntity> userRepository,
    IAuthService authService,
    IStorageService storageService) : IChainService
{
    private const long MaxLogoSizeBytes = 5 * 1024 * 1024;
    private static readonly string[] AllowedLogoContentTypes = ["image/png", "image/jpeg"];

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

    public async Task<Result<ChainListItemResponseDto>> GetCurrentChain(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ChainErrors.ChainNotFound;
        }

        var chain = await chainRepository.GetById(restaurantUser.ChainId);
        if (chain is null)
        {
            return ChainErrors.ChainNotFound;
        }

        return await BuildChainListItemResponseDto(chain);
    }

    public async Task<Result<ChainListItemResponseDto>> CreateChain(string name, ChainLogoUploadDto? logo, string adminEmail)
    {
        var adminEmailTaken = await userRepository.Any(user => user.Email == adminEmail);
        if (adminEmailTaken)
        {
            return ChainErrors.AdminEmailAlreadyExists;
        }

        string? logoUrl = null;
        if (logo is not null)
        {
            if (!AllowedLogoContentTypes.Contains(logo.ContentType))
            {
                return ChainErrors.InvalidLogoFileType;
            }

            if (logo.SizeBytes > MaxLogoSizeBytes)
            {
                return ChainErrors.LogoTooLarge;
            }

            var uploadResult = await storageService.Upload(logo.Stream, logo.FileName, StorageFolders.ChainLogos);
            if (!uploadResult.IsSuccess)
            {
                return uploadResult.Error;
            }

            logoUrl = uploadResult.Value;
        }

        var chain = new RestaurantChain(name, logoUrl);
        await chainRepository.Add(chain);

        var placeholderPasswordHash = authService.GeneratePlaceholderPasswordHash();
        var admin = new RestaurantChainAdmin(adminEmail, placeholderPasswordHash, string.Empty, chain.Id);
        await chainAdminRepository.Add(admin);

        await chainRepository.SaveChanges();

        var inviteResult = await authService.InviteUser(admin, chain.Name);
        if (!inviteResult.IsSuccess)
        {
            return inviteResult.Error;
        }

        return chain.ToChainListItemResponseDto(admin, restaurantCount: 0);
    }

    public async Task<Result> ResendInvite(Guid chainId)
    {
        var chain = await chainRepository.GetById(chainId);
        if (chain is null)
        {
            return ChainErrors.ChainNotFound;
        }

        var admin = await chainAdminRepository.GetFirstWhere(chainAdmin => chainAdmin.ChainId == chainId);
        if (admin is null)
        {
            return ChainErrors.ChainNotFound;
        }

        if (admin.IsProfileActivated)
        {
            return ChainErrors.AdminAlreadyActivated;
        }

        return await authService.InviteUser(admin, chain.Name);
    }

    public async Task<Result> DeleteChain(Guid chainId)
    {
        var chain = await chainRepository.GetById(chainId);
        if (chain is null)
        {
            return ChainErrors.ChainNotFound;
        }

        chainRepository.Remove(chain);
        await chainRepository.SaveChanges();

        return Result.Success();
    }

    private async Task<ChainListItemResponseDto> BuildChainListItemResponseDto(RestaurantChain chain)
    {
        var restaurantCount = (await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == chain.Id)).Count;
        var admin = await chainAdminRepository.GetFirstWhere(chainAdmin => chainAdmin.ChainId == chain.Id);

        return chain.ToChainListItemResponseDto(admin, restaurantCount);
    }
}
