namespace Restoranko.Domains.Restaurants.Dtos;

public sealed record CreateRestaurantRequestDto(string Name, AddressDto Address, AddressDto DeliveryAddress);
