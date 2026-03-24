using ArchTemplateDotNet.Application.Abstractions;

namespace ArchTemplateDotNet.Application.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<GetProductByIdResponse?>;
