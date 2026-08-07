using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Web.WebDtos;

namespace Restoranko.Domains.Restaurants.Web.Mappers;

public static class RestaurantRequestMapperExtensions
{
    public static Address ToAddress(this AddressWebDto addressWebDto) =>
        new(addressWebDto.Street, addressWebDto.City, addressWebDto.PostalCode, addressWebDto.Country);

    public static CreateRestaurantModelDto ToCreateRestaurantModelDto(this CreateRestaurantRequestWebDto request) =>
        new(request.Name, request.Address.ToAddress(), request.DeliveryAddress.ToAddress());

    public static UpdateRestaurantModelDto ToUpdateRestaurantModelDto(this UpdateRestaurantRequestWebDto request) =>
        new(request.Name, request.Address.ToAddress(), request.DeliveryAddress.ToAddress());
}
