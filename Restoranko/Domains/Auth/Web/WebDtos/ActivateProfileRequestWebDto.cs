namespace Restoranko.Domains.Auth.Web.WebDtos;

public sealed record ActivateProfileRequestWebDto(Guid Token, string NewPassword);
