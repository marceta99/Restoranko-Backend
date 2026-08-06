using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Dtos;

namespace Restoranko.Domains.Restaurants.Mappers;

public static class RestaurantRequestMapperExtensions
{
    public static Address ToAddress(this AddressDto addressDto) =>
        new(addressDto.Street, addressDto.City, addressDto.PostalCode, addressDto.Country);
}
