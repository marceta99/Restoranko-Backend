namespace Restoranko.Domains.Chains.Domain.DomainModelDtos;

public sealed record CreateChainModelDto(string Name, ChainLogoUploadModelDto? Logo, string AdminEmail, string AdminPhoneNumber);
