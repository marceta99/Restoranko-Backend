using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Domains.Restaurants.Domain.DomainModelDtos;

public sealed record CreateRestaurantModelDto(string Name, Address Address, Address DeliveryAddress, RestaurantPictureUploadModelDto? Picture);
