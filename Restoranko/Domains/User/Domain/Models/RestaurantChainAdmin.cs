namespace Restoranko.Domains.User.Domain.Models;

public sealed class RestaurantChainAdmin : RestaurantUser
{
    public string PhoneNumber { get; private set; }

    public RestaurantChainAdmin(string email, string passwordHash, string fullName, Guid chainId, string phoneNumber)
        : base(email, passwordHash, fullName, Role.RestaurantChainAdmin, chainId)
    {
        PhoneNumber = phoneNumber;
    }
}
