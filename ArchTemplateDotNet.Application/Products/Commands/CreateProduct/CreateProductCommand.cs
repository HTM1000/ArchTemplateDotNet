using ArchTemplateDotNet.Application.Abstractions;

namespace ArchTemplateDotNet.Application.Products.Commands.CreateProduct;

public sealed record CreateProductCommand(
    string Name,
    decimal Price,
    string Currency) : ICommand<CreateProductResponse>;
