namespace Restoranko.Domains.Restaurants.Dtos;

public sealed record RestaurantResponseDto(Guid Id, string Name, AddressDto Address, AddressDto DeliveryAddress);
