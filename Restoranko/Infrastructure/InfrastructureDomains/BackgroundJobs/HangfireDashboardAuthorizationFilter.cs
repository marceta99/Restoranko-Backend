using System.Text;
using Hangfire.Dashboard;
using Microsoft.Extensions.Options;
using Restoranko.Infrastructure.Settings;

namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;

// JWT bearer auth (how the rest of the API is secured) doesn't work for a page a browser
// navigates to directly, so the dashboard gets its own simple HTTP Basic Auth check instead.
public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var settings = httpContext.RequestServices.GetRequiredService<IOptions<HangfireSettings>>().Value;

        var authorizationHeader = httpContext.Request.Headers.Authorization.ToString();
        if (!authorizationHeader.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
        {
            ChallengeBasicAuth(httpContext);
            return false;
        }

        string decodedCredentials;
        try
        {
            var encodedCredentials = authorizationHeader["Basic ".Length..].Trim();
            decodedCredentials = Encoding.UTF8.GetString(Convert.FromBase64String(encodedCredentials));
        }
        catch (FormatException)
        {
            ChallengeBasicAuth(httpContext);
            return false;
        }

        var separatorIndex = decodedCredentials.IndexOf(':');
        if (separatorIndex < 0)
        {
            ChallengeBasicAuth(httpContext);
            return false;
        }

        var username = decodedCredentials[..separatorIndex];
        var password = decodedCredentials[(separatorIndex + 1)..];

        var isAuthorized = username == settings.DashboardUsername && password == settings.DashboardPassword;
        if (!isAuthorized)
        {
            ChallengeBasicAuth(httpContext);
        }

        return isAuthorized;
    }

    private static void ChallengeBasicAuth(HttpContext httpContext)
    {
        httpContext.Response.Headers.WWWAuthenticate = "Basic realm=\"Hangfire\"";
        httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
    }
}
