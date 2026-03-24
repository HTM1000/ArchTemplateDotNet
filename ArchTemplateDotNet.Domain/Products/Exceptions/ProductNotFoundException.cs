using ArchTemplateDotNet.Domain.Common;

namespace ArchTemplateDotNet.Domain.Products.Exceptions;

public sealed class ProductNotFoundException : DomainException
{
    public ProductNotFoundException(Guid id)
        : base($"Produto com Id '{id}' não foi encontrado.")
    {
    }
}
