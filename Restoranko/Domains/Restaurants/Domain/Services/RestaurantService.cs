using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Managers.Ports.Output;
using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Domains.Restaurants.Domain.Mappers;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Domain.Services;

public sealed class RestaurantService(
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IRestaurantManagerAssignmentRepository assignmentRepository,
    IStorageService storageService) : IRestaurantService
{
    public async Task<Result<RestaurantModelDto>> CreateRestaurant(Guid userId, CreateRestaurantModelDto request)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.RestaurantUserNotFound;
        }

        string? pictureUrl = null;
        if (request.Picture is not null)
        {
            var pictureUploadResult = await storageService.Upload(
                request.Picture.Stream, request.Picture.FileName, request.Picture.ContentType, request.Picture.SizeBytes, StorageFolders.RestaurantPictures);
            if (!pictureUploadResult.IsSuccess)
            {
                return pictureUploadResult.Error;
            }

            pictureUrl = pictureUploadResult.Value;
        }

        var restaurant = new Restaurant(restaurantUser.ChainId, request.Name, request.Address, request.DeliveryAddress, pictureUrl);

        var createdRestaurant = await restaurantRepository.AddAndReturn(restaurant);
        await restaurantRepository.SaveChanges();

        return createdRestaurant.ToRestaurantModelDto();
    }

    public async Task<Result<IReadOnlyList<RestaurantModelDto>>> ListRestaurants(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.RestaurantUserNotFound;
        }

        if (restaurantUser is RestaurantManager)
        {
            var assignedRestaurants = await assignmentRepository.GetAssignedRestaurants(userId);

            return assignedRestaurants.Select(restaurant => restaurant.ToRestaurantModelDto()).ToList();
        }

        var restaurants = await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == restaurantUser.ChainId);

        return restaurants.Select(restaurant => restaurant.ToRestaurantModelDto()).ToList();
    }

    public async Task<Result<RestaurantModelDto>> UpdateRestaurant(Guid userId, Guid restaurantId, UpdateRestaurantModelDto request)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.RestaurantUserNotFound;
        }

        var restaurant = await restaurantRepository.GetById(restaurantId);
        if (restaurant is null || restaurant.ChainId != restaurantUser.ChainId)
        {
            return RestaurantErrors.RestaurantNotFound;
        }

        var pictureUrl = restaurant.PictureUrl;
        if (request.Picture is not null)
        {
            var pictureUploadResult = await storageService.Upload(
                request.Picture.Stream, request.Picture.FileName, request.Picture.ContentType, request.Picture.SizeBytes, StorageFolders.RestaurantPictures);
            if (!pictureUploadResult.IsSuccess)
            {
                return pictureUploadResult.Error;
            }

            pictureUrl = pictureUploadResult.Value;
        }

        restaurant.UpdateDetails(request.Name, request.Address, request.DeliveryAddress, pictureUrl);
        await restaurantRepository.SaveChanges();

        return restaurant.ToRestaurantModelDto();
    }
}
