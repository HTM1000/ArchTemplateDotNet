namespace ArchTemplateDotNet.Application.Products.Queries.GetProductById;

public sealed record GetProductByIdResponse(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    bool IsActive);
