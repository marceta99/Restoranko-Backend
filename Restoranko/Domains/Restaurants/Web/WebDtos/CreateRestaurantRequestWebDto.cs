using Microsoft.AspNetCore.Http;

namespace Restoranko.Domains.Restaurants.Web.WebDtos;

public sealed record CreateRestaurantRequestWebDto(string Name, AddressWebDto Address, AddressWebDto DeliveryAddress, IFormFile? Picture);
