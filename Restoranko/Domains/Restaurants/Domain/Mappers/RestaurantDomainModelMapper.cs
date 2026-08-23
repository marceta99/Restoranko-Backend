using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Domains.Restaurants.Domain.Mappers;

public static class RestaurantDomainModelMapper
{
    public static RestaurantModelDto ToRestaurantModelDto(this Restaurant restaurant, int openOrdersCount, int managersCount) =>
        new(restaurant.Id, restaurant.Name, restaurant.Address, restaurant.DeliveryAddress, restaurant.PictureUrl, openOrdersCount, managersCount);
}
