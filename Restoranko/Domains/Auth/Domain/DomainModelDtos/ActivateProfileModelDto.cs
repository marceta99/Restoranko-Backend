namespace Restoranko.Domains.Auth.Domain.DomainModelDtos;

public sealed record ActivateProfileModelDto(Guid Token, string NewPassword);
