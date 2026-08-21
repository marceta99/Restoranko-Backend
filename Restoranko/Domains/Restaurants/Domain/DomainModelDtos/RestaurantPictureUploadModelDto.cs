namespace Restoranko.Domains.Restaurants.Domain.DomainModelDtos;

public sealed record RestaurantPictureUploadModelDto(Stream Stream, string FileName, string ContentType, long SizeBytes);
