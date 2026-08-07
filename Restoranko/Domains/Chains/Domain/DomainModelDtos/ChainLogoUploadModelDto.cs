namespace Restoranko.Domains.Chains.Domain.DomainModelDtos;

public sealed record ChainLogoUploadModelDto(Stream Stream, string FileName, string ContentType, long SizeBytes);
