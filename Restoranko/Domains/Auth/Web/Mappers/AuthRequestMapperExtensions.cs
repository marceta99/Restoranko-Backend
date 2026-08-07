using Restoranko.Domains.Auth.Domain.DomainModelDtos;
using Restoranko.Domains.Auth.Web.WebDtos;

namespace Restoranko.Domains.Auth.Web.Mappers;

public static class AuthRequestMapperExtensions
{
    public static LoginModelDto ToLoginModelDto(this LoginRequestWebDto loginRequestWebDto) =>
        new(loginRequestWebDto.Email, loginRequestWebDto.Password);

    public static ActivateProfileModelDto ToActivateProfileModelDto(this ActivateProfileRequestWebDto activateProfileRequestWebDto) =>
        new(activateProfileRequestWebDto.Token, activateProfileRequestWebDto.NewPassword);
}
