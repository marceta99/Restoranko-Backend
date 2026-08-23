using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Web.WebDtos;

namespace Restoranko.Domains.Restaurants.Web.Mappers;

public static class RestaurantResponseMapperExtensions
{
    public static AddressWebDto ToAddressWebDto(this Address address) =>
        new(address.Street, address.City, address.PostalCode, address.Country);

    public static RestaurantResponseWebDto ToRestaurantResponseWebDto(this RestaurantModelDto restaurantModelDto) =>
        new(
            restaurantModelDto.Id,
            restaurantModelDto.Name,
            restaurantModelDto.Address.ToAddressWebDto(),
            restaurantModelDto.DeliveryAddress.ToAddressWebDto(),
            restaurantModelDto.PictureUrl,
            restaurantModelDto.OpenOrdersCount,
            restaurantModelDto.ManagersCount);
}
