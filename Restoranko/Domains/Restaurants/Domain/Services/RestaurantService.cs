using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Managers.Ports.Output;
using Restoranko.Domains.Ordering.Domain.Models;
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
    IRepository<Order> orderRepository,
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

        return await BuildRestaurantModelDto(createdRestaurant);
    }

    public async Task<Result<IReadOnlyList<RestaurantModelDto>>> ListRestaurants(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.RestaurantUserNotFound;
        }

        var restaurants = restaurantUser is RestaurantManager
            ? await assignmentRepository.GetAssignedRestaurants(userId)
            : await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == restaurantUser.ChainId);

        var result = new List<RestaurantModelDto>();
        foreach (var restaurant in restaurants)
        {
            result.Add(await BuildRestaurantModelDto(restaurant));
        }

        return result;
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

        return await BuildRestaurantModelDto(restaurant);
    }

    private async Task<RestaurantModelDto> BuildRestaurantModelDto(Restaurant restaurant)
    {
        var openOrdersCount = (await orderRepository.GetAllWhere(order =>
            order.RestaurantId == restaurant.Id
            && order.Status == OrderStatus.Placed
            && order.SupplierOrders.Any(supplierOrder => supplierOrder.DeliveryStatus != DeliveryStatus.RestaurantReceivedOrder))).Count;

        var managersCount = (await assignmentRepository.GetAllWhere(assignment => assignment.RestaurantId == restaurant.Id)).Count;

        return restaurant.ToRestaurantModelDto(openOrdersCount, managersCount);
    }
}
