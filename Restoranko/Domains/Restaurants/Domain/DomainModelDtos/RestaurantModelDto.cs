using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Domains.Restaurants.Domain.DomainModelDtos;

public sealed record RestaurantModelDto(
    Guid Id, string Name, Address Address, Address DeliveryAddress, string? PictureUrl, int OpenOrdersCount, int ManagersCount);
