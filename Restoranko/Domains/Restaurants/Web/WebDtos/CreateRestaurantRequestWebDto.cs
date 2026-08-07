namespace Restoranko.Domains.Restaurants.Web.WebDtos;

public sealed record CreateRestaurantRequestWebDto(string Name, AddressWebDto Address, AddressWebDto DeliveryAddress);
