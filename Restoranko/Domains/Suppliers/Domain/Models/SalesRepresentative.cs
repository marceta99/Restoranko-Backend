namespace Restoranko.Domains.Suppliers.Domain.Models;

public sealed class SalesRepresentative
{
    public Guid Id { get; private set; }
    public Guid SupplierId { get; private set; }
    public string FullName { get; private set; }
    public string PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public Channel PreferredChannel { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public SalesRepresentative(Guid supplierId, string fullName, string phoneNumber, Channel preferredChannel, string? email = null)
    {
        Id = Guid.CreateVersion7();
        SupplierId = supplierId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Email = email;
        PreferredChannel = preferredChannel;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string fullName, string phoneNumber, string? email, Channel preferredChannel)
    {
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Email = email;
        PreferredChannel = preferredChannel;
    }

    public void SetPreferredChannel(Channel preferredChannel)
    {
        PreferredChannel = preferredChannel;
    }
}
