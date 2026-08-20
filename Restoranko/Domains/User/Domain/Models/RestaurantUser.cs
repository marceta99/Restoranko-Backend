namespace Restoranko.Domains.User.Domain.Models;

public abstract class RestaurantUser : User
{
    private const int PasswordSetupTokenValidDays = 7;

    public Guid ChainId { get; private set; }
    public bool IsProfileActivated { get; private set; }
    public Guid? PasswordSetupToken { get; private set; }
    public DateTime? PasswordSetupTokenExpiresAt { get; private set; }
    public string PhoneNumber { get; private set; }

    protected RestaurantUser(string email, string passwordHash, string fullName, Role role, Guid chainId, string phoneNumber)
        : base(email, passwordHash, fullName, role)
    {
        ChainId = chainId;
        IsProfileActivated = false;
        PhoneNumber = phoneNumber;
    }

    public void UpdatePhoneNumber(string phoneNumber)
    {
        PhoneNumber = phoneNumber;
    }

    public void GeneratePasswordSetupToken()
    {
        PasswordSetupToken = Guid.NewGuid();
        PasswordSetupTokenExpiresAt = DateTime.UtcNow.AddDays(PasswordSetupTokenValidDays);
    }

    public bool ActivateProfile(Guid token, string newPasswordHash)
    {
        if (PasswordSetupToken != token || PasswordSetupTokenExpiresAt is null
            || DateTime.UtcNow > PasswordSetupTokenExpiresAt)
        {
            return false;
        }

        SetPasswordHash(newPasswordHash);
        IsProfileActivated = true;
        PasswordSetupToken = null;
        PasswordSetupTokenExpiresAt = null;

        return true;
    }
}
