using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Auth.Dtos;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Auth.Adapters.Input;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var accessToken = await authService.Login(request.Email, request.Password);

        return accessToken.IsSuccess
            ? Ok(new LoginResponseDto(accessToken.Value))
            : accessToken.Error.ToErrorResponse();
    }

    [HttpPost("activate-profile")]
    public async Task<IActionResult> ActivateProfile(ActivateProfileRequestDto request)
    {
        var accessToken = await authService.ActivateProfile(request.Token, request.NewPassword);

        return accessToken.IsSuccess
            ? Ok(new ActivateProfileResponseDto(accessToken.Value))
            : accessToken.Error.ToErrorResponse();
    }
}
