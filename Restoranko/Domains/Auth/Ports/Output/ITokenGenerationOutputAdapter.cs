using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Auth.Ports.Output;

public interface ITokenGenerationOutputAdapter
{
    string GenerateAccessToken(UserEntity user);
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}
