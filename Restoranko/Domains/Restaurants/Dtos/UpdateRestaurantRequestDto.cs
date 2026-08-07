namespace Restoranko.Domains.Restaurants.Dtos;

public sealed record UpdateRestaurantRequestDto(string Name, AddressDto Address, AddressDto DeliveryAddress);
