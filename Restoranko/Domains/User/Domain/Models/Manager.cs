namespace Restoranko.Domains.User.Domain.Models;

public sealed class Manager : User
{
    public Guid ChainId { get; private set; }
    public ManagerType ManagerType { get; private set; }
    public string PhoneNumber { get; private set; }

    public Manager(string email, string passwordHash, string fullName, Guid chainId, ManagerType managerType, string phoneNumber)
        : base(email, passwordHash, fullName, Role.Manager)
    {
        ChainId = chainId;
        ManagerType = managerType;
        PhoneNumber = phoneNumber;
    }
}
