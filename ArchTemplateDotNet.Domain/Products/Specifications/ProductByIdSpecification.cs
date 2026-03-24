using ArchTemplateDotNet.Domain.Specifications;

namespace ArchTemplateDotNet.Domain.Products.Specifications;

public sealed class ProductByIdSpecification : BaseSpecification<Product>
{
    public ProductByIdSpecification(Guid id)
        : base(p => p.Id == id)
    {
    }
}
