namespace Restoranko.Infrastructure.Middleware;

public static class MiddlewareExtensions
{
    public static WebApplication UseCustomMiddlewares(this WebApplication app)
    {
        app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();

        return app;
    }
}
