namespace Restoranko.Domains.Products.Domain.DomainModelDtos;

public sealed record ProductPictureUploadModelDto(Stream Stream, string FileName, string ContentType, long SizeBytes);
