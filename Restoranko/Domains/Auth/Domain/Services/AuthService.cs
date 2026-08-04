using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Auth.Ports.Output;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Auth.Domain.Services;

public sealed class AuthService(
    IRepository<UserEntity> userRepository,
    ITokenGenerationOutputAdapter tokenGenerationOutputAdapter) : IAuthService
{
    public async Task<Result<string>> Login(string email, string password)
    {
        var user = await userRepository.GetFirstWhere(u => u.Email == email);
        if (user is null || !tokenGenerationOutputAdapter.VerifyPassword(password, user.PasswordHash))
        {
            return Error.Unauthorized("Auth.InvalidCredentials", "Invalid email or password.");
        }

        return tokenGenerationOutputAdapter.GenerateAccessToken(user);
    }
}
