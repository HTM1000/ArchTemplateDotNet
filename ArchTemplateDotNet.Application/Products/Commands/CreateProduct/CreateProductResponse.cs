namespace ArchTemplateDotNet.Application.Products.Commands.CreateProduct;

public sealed record CreateProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    string Currency,
    bool IsActive);
