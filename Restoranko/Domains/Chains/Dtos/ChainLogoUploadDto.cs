namespace Restoranko.Domains.Chains.Dtos;

public sealed record ChainLogoUploadDto(Stream Stream, string FileName, string ContentType, long SizeBytes);
