namespace Restoranko.Domains.Restaurants.Domain.Models;

public sealed class Restaurant
{
    public Guid Id { get; private set; }
    public Guid ChainId { get; private set; }
    public string Name { get; private set; } = null!;
    public Address Address { get; private set; } = null!;
    public Address DeliveryAddress { get; private set; } = null!;
    public string? PictureUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Restaurant() { }

    public Restaurant(Guid chainId, string name, Address address, Address deliveryAddress, string? pictureUrl = null)
    {
        Id = Guid.CreateVersion7();
        ChainId = chainId;
        Name = name;
        Address = address;
        DeliveryAddress = deliveryAddress;
        PictureUrl = pictureUrl;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, Address address, Address deliveryAddress, string? pictureUrl)
    {
        Name = name;
        Address = address;
        DeliveryAddress = deliveryAddress;
        PictureUrl = pictureUrl;
    }
}
