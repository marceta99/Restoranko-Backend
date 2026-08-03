namespace Restoranko.Domains.User.Domain.Models;

public sealed class RestaurantAdmin : User
{
    public Guid ChainId { get; private set; }

    public RestaurantAdmin(string email, string passwordHash, string fullName, Guid chainId)
        : base(email, passwordHash, fullName, Role.RestaurantAdmin)
    {
        ChainId = chainId;
    }
}
