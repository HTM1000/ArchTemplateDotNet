using ArchTemplateDotNet.Domain.Specifications;

namespace ArchTemplateDotNet.Domain.Products.Specifications;

public sealed class ActiveProductsSpecification : BaseSpecification<Product>
{
    public ActiveProductsSpecification()
        : base(p => p.IsActive)
    {
        ApplyOrderBy(p => p.Name);
    }
}
