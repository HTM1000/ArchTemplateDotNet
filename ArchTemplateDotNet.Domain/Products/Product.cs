using ArchTemplateDotNet.Domain.Common;
using ArchTemplateDotNet.Domain.Products.Events;

namespace ArchTemplateDotNet.Domain.Products;

public sealed class Product : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public bool IsActive { get; private set; }

    private Product() { } // EF Core

    private Product(string name, Money price)
    {
        Name = name;
        Price = price;
        IsActive = true;
    }

    public static Product Create(string name, Money price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("O nome do produto não pode ser vazio.");

        var product = new Product(name, price);
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Name));
        return product;
    }

    public void UpdatePrice(Money newPrice)
    {
        if (newPrice == Price) return;

        var oldPrice = Price;
        Price = newPrice;
        AddDomainEvent(new ProductPriceChangedEvent(Id, oldPrice, newPrice));
    }

    public void Deactivate() => IsActive = false;

    public void Activate() => IsActive = true;
}
