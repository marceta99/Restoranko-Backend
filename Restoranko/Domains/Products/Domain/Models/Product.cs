namespace Restoranko.Domains.Products.Domain.Models;

public sealed class Product
{
    public Guid Id { get; private set; }
    public Guid ChainId { get; private set; }
    public string Name { get; private set; }
    public ProductCategory Category { get; private set; }
    public UnitOfMeasure UnitOfMeasure { get; private set; }
    public string? PictureUrl { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Product(Guid chainId, string name, ProductCategory category, UnitOfMeasure unitOfMeasure, string? pictureUrl = null)
    {
        Id = Guid.CreateVersion7();
        ChainId = chainId;
        Name = name;
        Category = category;
        UnitOfMeasure = unitOfMeasure;
        PictureUrl = pictureUrl;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, ProductCategory category, UnitOfMeasure unitOfMeasure, string? pictureUrl)
    {
        Name = name;
        Category = category;
        UnitOfMeasure = unitOfMeasure;
        PictureUrl = pictureUrl;
    }
}
