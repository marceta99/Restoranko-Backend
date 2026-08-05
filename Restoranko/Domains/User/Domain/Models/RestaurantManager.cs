namespace Restoranko.Domains.User.Domain.Models;

public sealed class RestaurantManager : RestaurantUser
{
    public ManagerType ManagerType { get; private set; }
    public string PhoneNumber { get; private set; }

    public RestaurantManager(string email, string passwordHash, string fullName, Guid chainId, ManagerType managerType, string phoneNumber)
        : base(email, passwordHash, fullName, Role.RestaurantManager, chainId)
    {
        ManagerType = managerType;
        PhoneNumber = phoneNumber;
    }
}
