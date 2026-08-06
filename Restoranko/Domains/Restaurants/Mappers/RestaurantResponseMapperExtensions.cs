using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Dtos;

namespace Restoranko.Domains.Restaurants.Mappers;

public static class RestaurantResponseMapperExtensions
{
    public static AddressDto ToAddressDto(this Address address) =>
        new(address.Street, address.City, address.PostalCode, address.Country);

    public static RestaurantResponseDto ToRestaurantResponseDto(this Restaurant restaurant) =>
        new(restaurant.Id, restaurant.Name, restaurant.Address.ToAddressDto(), restaurant.DeliveryAddress.ToAddressDto());
}
