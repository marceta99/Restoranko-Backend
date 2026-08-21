using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Web.WebDtos;

namespace Restoranko.Domains.Restaurants.Web.Mappers;

public static class RestaurantRequestMapperExtensions
{
    public static Address ToAddress(this AddressWebDto addressWebDto) =>
        new(addressWebDto.Street, addressWebDto.City, addressWebDto.PostalCode, addressWebDto.Country);

    public static CreateRestaurantModelDto ToCreateRestaurantModelDto(this CreateRestaurantRequestWebDto request)
    {
        RestaurantPictureUploadModelDto? picture = request.Picture is null
            ? null
            : new RestaurantPictureUploadModelDto(request.Picture.OpenReadStream(), request.Picture.FileName, request.Picture.ContentType, request.Picture.Length);

        return new CreateRestaurantModelDto(request.Name, request.Address.ToAddress(), request.DeliveryAddress.ToAddress(), picture);
    }

    public static UpdateRestaurantModelDto ToUpdateRestaurantModelDto(this UpdateRestaurantRequestWebDto request)
    {
        RestaurantPictureUploadModelDto? picture = request.Picture is null
            ? null
            : new RestaurantPictureUploadModelDto(request.Picture.OpenReadStream(), request.Picture.FileName, request.Picture.ContentType, request.Picture.Length);

        return new UpdateRestaurantModelDto(request.Name, request.Address.ToAddress(), request.DeliveryAddress.ToAddress(), picture);
    }
}
