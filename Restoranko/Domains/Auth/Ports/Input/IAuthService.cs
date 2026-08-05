using Restoranko.Domains.User.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Ports.Input;

public interface IAuthService
{
    Task<Result<string>> Login(string email, string password);

    Task<Result> InviteUser(RestaurantUser user, string organizationName);

    Task<Result<string>> ActivateProfile(Guid token, string newPassword);

    string GeneratePlaceholderPasswordHash();
}
