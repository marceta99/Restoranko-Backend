namespace Restoranko.Domains.Restaurants.Web.WebDtos;

public sealed record UpdateRestaurantRequestWebDto(string Name, AddressWebDto Address, AddressWebDto DeliveryAddress);
