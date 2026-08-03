namespace Restoranko.Domains.User.Domain.Models;

public sealed class SuperAdmin : User
{
    public SuperAdmin(string email, string passwordHash, string fullName)
        : base(email, passwordHash, fullName, Role.SuperAdmin)
    {
    }
}
