using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Auth.Dtos;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Adapters.Input;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var result = await authService.Login(request.Email, request.Password);

        if (result.IsSuccess)
        {
            return Ok(new LoginResponseDto(result.Value));
        }

        return result.Error.Type switch
        {
            ErrorType.Validation => BadRequest(new { result.Error.Code, result.Error.Message }),
            ErrorType.Unauthorized => Unauthorized(new { result.Error.Code, result.Error.Message }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { result.Error.Code, result.Error.Message })
        };
    }
}
