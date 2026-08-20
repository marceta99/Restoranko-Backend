namespace Restoranko.Domains.User.Domain.Models;

public abstract class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string FullName { get; private set; }
    public Role Role { get; private set; }
    public int TokenVersion { get; private set; }
    public DateTime CreatedAt { get; private set; }

    protected User(string email, string passwordHash, string fullName, Role role)
    {
        Id = Guid.CreateVersion7();
        Email = email;
        PasswordHash = passwordHash;
        FullName = fullName;
        Role = role;
        TokenVersion = 1;
        CreatedAt = DateTime.UtcNow;
    }

    protected void SetPasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
    }

    public void UpdateFullName(string fullName)
    {
        FullName = fullName;
    }
}
