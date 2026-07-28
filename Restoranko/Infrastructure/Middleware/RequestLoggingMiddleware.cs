namespace Restoranko.Infrastructure.Middleware;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();

        var body = await new StreamReader(context.Request.Body).ReadToEndAsync();
        logger.LogInformation("Incoming request: {Method} {Path} {Body}", context.Request.Method, context.Request.Path, body);

        context.Request.Body.Position = 0;

        await next(context);
    }
}
