using Microsoft.AspNetCore.Mvc;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.Web;

public static class ErrorExtensions
{
    public static IActionResult ToErrorResponse(this Error error)
    {
        var body = new { error.Code, error.Message };

        return error.Type switch
        {
            ErrorType.Validation => new BadRequestObjectResult(body),
            ErrorType.NotFound => new NotFoundObjectResult(body),
            ErrorType.Conflict => new ConflictObjectResult(body),
            ErrorType.Unauthorized => new UnauthorizedObjectResult(body),
            ErrorType.Forbidden => new ObjectResult(body) { StatusCode = StatusCodes.Status403Forbidden },
            _ => new ObjectResult(body) { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }
}
