using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Ports.Input;

public interface IAuthService
{
    Task<Result<string>> Login(string email, string password);
}
