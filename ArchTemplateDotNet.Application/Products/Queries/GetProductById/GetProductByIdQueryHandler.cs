using ArchTemplateDotNet.Application.Abstractions;
using ArchTemplateDotNet.Domain.Interfaces;
using ArchTemplateDotNet.Domain.Products.Interfaces;
using ArchTemplateDotNet.Domain.Products.Specifications;

namespace ArchTemplateDotNet.Application.Products.Queries.GetProductById;

public sealed class GetProductByIdQueryHandler(IProductRepository repository)
    : IQueryHandler<GetProductByIdQuery, GetProductByIdResponse?>
{
    public async Task<GetProductByIdResponse?> Handle(
        GetProductByIdQuery request,
        CancellationToken cancellationToken)
    {
        var spec = new ProductByIdSpecification(request.Id);
        var product = await repository.FirstOrDefaultAsync(spec, cancellationToken);

        if (product is null) return null;

        return new GetProductByIdResponse(
            product.Id,
            product.Name,
            product.Price.Amount,
            product.Price.Currency,
            product.IsActive);
    }
}
