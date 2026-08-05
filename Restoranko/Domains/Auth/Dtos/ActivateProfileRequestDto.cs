namespace Restoranko.Domains.Auth.Dtos;

public sealed record ActivateProfileRequestDto(Guid Token, string NewPassword);
