using Restoranko.Domains.Auth.Domain.DomainModelDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Ports.Input;

public interface IAuthService
{
    Task<Result<string>> Login(LoginModelDto request);

    Task<Result> InviteUser(RestaurantUser user, string organizationName);

    Task<Result<string>> ActivateProfile(ActivateProfileModelDto request);

    string GeneratePlaceholderPasswordHash();
}
