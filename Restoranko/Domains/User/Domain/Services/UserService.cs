using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.User.Ports.Input;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Domain.Services;

public sealed class UserService(
    IRepository<UserEntity> userRepository,
    IRepository<RestaurantManagerAssignment> assignmentRepository,
    IRepository<Restaurant> restaurantRepository) : IUserService
{
    public async Task<Result<UserEntity>> GetCurrentUser(Guid userId)
    {
        var user = await userRepository.GetById(userId);
        if (user is null)
        {
            return UserErrors.UserNotFound;
        }

        return user;
    }

    public async Task<Result<UserEntity>> UpdateProfile(Guid userId, string fullName, string? phoneNumber)
    {
        var user = await userRepository.GetById(userId);
        if (user is null)
        {
            return UserErrors.UserNotFound;
        }

        user.UpdateFullName(fullName);

        if (user is RestaurantUser restaurantUser)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return UserErrors.PhoneNumberRequired;
            }

            restaurantUser.UpdatePhoneNumber(phoneNumber);
        }

        await userRepository.SaveChanges();

        return user;
    }

    public async Task<IReadOnlyList<AssignedRestaurantModelDto>> GetAssignedRestaurants(UserEntity user)
    {
        if (user is RestaurantChainAdmin chainAdmin)
        {
            var chainRestaurants = await restaurantRepository.GetAllWhere(
                restaurant => restaurant.ChainId == chainAdmin.ChainId);

            return chainRestaurants.Select(ToAssignedRestaurantModelDto).ToList();
        }

        var assignments = await assignmentRepository.GetAllWhere(assignment => assignment.ManagerId == user.Id);
        if (assignments.Count == 0)
        {
            return [];
        }

        var restaurantIds = assignments.Select(assignment => assignment.RestaurantId).ToList();
        var restaurants = await restaurantRepository.GetAllWhere(restaurant => restaurantIds.Contains(restaurant.Id));

        return restaurants.Select(ToAssignedRestaurantModelDto).ToList();
    }

    private static AssignedRestaurantModelDto ToAssignedRestaurantModelDto(Restaurant restaurant) =>
        new(restaurant.Id, restaurant.Name, restaurant.Address.Street, restaurant.Address.City);
}
