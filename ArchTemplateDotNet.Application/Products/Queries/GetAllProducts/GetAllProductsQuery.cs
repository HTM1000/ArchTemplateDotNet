using ArchTemplateDotNet.Application.Abstractions;
using ArchTemplateDotNet.Application.Products.Queries.GetProductById;

namespace ArchTemplateDotNet.Application.Products.Queries.GetAllProducts;

public sealed record GetAllProductsQuery : IQuery<IReadOnlyList<GetProductByIdResponse>>;
