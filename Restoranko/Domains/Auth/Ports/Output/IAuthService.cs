using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Auth.Ports.Output;

public interface IAuthService
{
    string GenerateAccessToken(UserEntity user);
}
