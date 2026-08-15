using Microsoft.Extensions.Options;
using Restoranko.Domains.Auth.Domain.DomainModelDtos;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Auth.Ports.Output;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Email;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Infrastructure.Settings;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Auth.Domain.Services;

public sealed class AuthService(
    IRepository<UserEntity> userRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    ITokenGenerationOutputAdapter tokenGenerationOutputAdapter,
    IEmailSendingService emailSendingService,
    IOptions<ClientSettings> clientSettings) : IAuthService
{
    private readonly ClientSettings _clientSettings = clientSettings.Value;

    public async Task<Result<string>> Login(LoginModelDto request)
    {
        var user = await userRepository.GetFirstWhere(user => user.Email == request.Email);
        if (user is null || !tokenGenerationOutputAdapter.VerifyPassword(request.Password, user.PasswordHash))
        {
            return AuthErrors.InvalidCredentials;
        }

        return tokenGenerationOutputAdapter.GenerateAccessToken(user);
    }

    public async Task<Result> InviteUser(RestaurantUser user, string organizationName)
    {
        user.GeneratePasswordSetupToken();
        await restaurantUserRepository.SaveChanges();

        var setPasswordUrl = $"{_clientSettings.BaseUrl}/activate-account?token={user.PasswordSetupToken}";
        var subject = $"You've been invited to {organizationName} on Restoranko";
        var body = $"<p>You've been invited to join {organizationName} on Restoranko.</p>" +
                   $"<p><a href=\"{setPasswordUrl}\">Set your password to activate your account</a></p>";

        return await emailSendingService.SendAsync(user.Email, organizationName, subject, body);
    }

    public async Task<Result<string>> ActivateProfile(ActivateProfileModelDto request)
    {
        var restaurantUser = await restaurantUserRepository.GetFirstWhere(restaurantUser => restaurantUser.PasswordSetupToken == request.Token);
        if (restaurantUser is null)
        {
            return AuthErrors.InvalidInviteToken;
        }

        var newPasswordHash = tokenGenerationOutputAdapter.HashPassword(request.NewPassword);
        if (!restaurantUser.ActivateProfile(request.Token, newPasswordHash))
        {
            return AuthErrors.InviteTokenExpired;
        }

        await restaurantUserRepository.SaveChanges();

        return tokenGenerationOutputAdapter.GenerateAccessToken(restaurantUser);
    }

    public string GeneratePlaceholderPasswordHash()
    {
        return tokenGenerationOutputAdapter.HashPassword(Guid.NewGuid().ToString());
    }
}
