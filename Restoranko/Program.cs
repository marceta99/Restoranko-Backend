using System.Text.Json.Serialization;
using Hangfire;
using Hangfire.Dashboard;
using Restoranko.Infrastructure.BackgroundJobs;
using Restoranko.Infrastructure.DIExtensions;
using Restoranko.Infrastructure.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddCorsPolicy(builder.Configuration);
builder.Services.AddSettings(builder.Configuration);
builder.Services.AddOutputAdapters();
builder.Services.AddInfrastructureDomains();
builder.Services.AddDomainServices();
builder.Services.AddHangfireJobs(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddRoleAuthorizationPolicies();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCustomMiddlewares();

app.UseCors(CorsPolicyExtensions.PolicyName);

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseMiddleware<TokenVersionMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter()],
});

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("Health");

var urls = builder.Configuration["urls"] ?? Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
var swaggerDisplay = string.IsNullOrEmpty(urls)
    ? "/swagger/index.html"
    : urls.Split(';', ',').FirstOrDefault()?.Trim().TrimEnd('/') + "/swagger/index.html";
Console.WriteLine();
Console.WriteLine("  Swagger UI: " + swaggerDisplay);
Console.WriteLine();

app.Run();
