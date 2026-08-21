namespace Restoranko.Domains.Chains.Domain.Models;

public sealed class RestaurantChain
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? LogoUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public RestaurantChain(string name, string? logoUrl = null)
    {
        Id = Guid.CreateVersion7();
        Name = name;
        LogoUrl = logoUrl;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string? logoUrl)
    {
        Name = name;
        LogoUrl = logoUrl;
    }
}
