using Api.Domain.Common;
using Api.Domain.ValueObjects;

namespace Api.Domain.Entities;

public class Product : Entity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public Money Price { get; private set; }
    public string Sku { get; private set; }

    private Product() // Para EF Core
    {
        Name = string.Empty;
        Description = string.Empty;
        Price = null!;
        Sku = string.Empty;
    }

    public Product(string name, string description, Money price, string sku)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));
        
        if (string.IsNullOrWhiteSpace(sku))
            throw new ArgumentException("El SKU es obligatorio.", nameof(sku));

        Name = name;
        Description = description;
        Price = price ?? throw new ArgumentNullException(nameof(price));
        Sku = sku.ToUpperInvariant();
    }

    public void UpdateDetails(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("El nombre es obligatorio.", nameof(name));

        Name = name;
        Description = description;
    }

    public void UpdatePrice(Money price)
    {
        Price = price ?? throw new ArgumentNullException(nameof(price));
    }
}
