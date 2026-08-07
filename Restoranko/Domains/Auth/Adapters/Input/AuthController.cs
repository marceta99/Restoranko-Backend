using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Auth.Web.Mappers;
using Restoranko.Domains.Auth.Web.WebDtos;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Auth.Adapters.Input;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestWebDto request)
    {
        var accessToken = await authService.Login(request.ToLoginModelDto());

        return accessToken.IsSuccess
            ? Ok(new LoginResponseWebDto(accessToken.Value))
            : accessToken.Error.ToErrorResponse();
    }

    [HttpPost("activate-profile")]
    public async Task<IActionResult> ActivateProfile(ActivateProfileRequestWebDto request)
    {
        var accessToken = await authService.ActivateProfile(request.ToActivateProfileModelDto());

        return accessToken.IsSuccess
            ? Ok(new ActivateProfileResponseWebDto(accessToken.Value))
            : accessToken.Error.ToErrorResponse();
    }
}
