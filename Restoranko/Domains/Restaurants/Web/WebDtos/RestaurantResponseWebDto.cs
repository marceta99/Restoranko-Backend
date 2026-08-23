namespace Restoranko.Domains.Restaurants.Web.WebDtos;

public sealed record RestaurantResponseWebDto(
    Guid Id, string Name, AddressWebDto Address, AddressWebDto DeliveryAddress, string? PictureUrl, int OpenOrdersCount, int ManagersCount);
