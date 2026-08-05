namespace Restoranko.Domains.User.Domain.Models;

public sealed class RestaurantChainAdmin : RestaurantUser
{
    public RestaurantChainAdmin(string email, string passwordHash, string fullName, Guid chainId)
        : base(email, passwordHash, fullName, Role.RestaurantChainAdmin, chainId)
    {
    }
}
