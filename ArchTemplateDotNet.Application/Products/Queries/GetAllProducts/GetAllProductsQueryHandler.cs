using ArchTemplateDotNet.Application.Abstractions;
using ArchTemplateDotNet.Application.Products.Queries.GetProductById;
using ArchTemplateDotNet.Domain.Interfaces;
using ArchTemplateDotNet.Domain.Products.Interfaces;
using ArchTemplateDotNet.Domain.Products.Specifications;

namespace ArchTemplateDotNet.Application.Products.Queries.GetAllProducts;

public sealed class GetAllProductsQueryHandler(IProductRepository repository)
    : IQueryHandler<GetAllProductsQuery, IReadOnlyList<GetProductByIdResponse>>
{
    public async Task<IReadOnlyList<GetProductByIdResponse>> Handle(
        GetAllProductsQuery request,
        CancellationToken cancellationToken)
    {
        var spec = new ActiveProductsSpecification();
        var products = await repository.ListAsync(spec, cancellationToken);

        return products.Select(p => new GetProductByIdResponse(
            p.Id,
            p.Name,
            p.Price.Amount,
            p.Price.Currency,
            p.IsActive)).ToList();
    }
}
