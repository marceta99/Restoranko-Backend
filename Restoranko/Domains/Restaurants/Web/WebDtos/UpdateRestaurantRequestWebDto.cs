using Microsoft.AspNetCore.Http;

namespace Restoranko.Domains.Restaurants.Web.WebDtos;

public sealed record UpdateRestaurantRequestWebDto(string Name, AddressWebDto Address, AddressWebDto DeliveryAddress, IFormFile? Picture);
