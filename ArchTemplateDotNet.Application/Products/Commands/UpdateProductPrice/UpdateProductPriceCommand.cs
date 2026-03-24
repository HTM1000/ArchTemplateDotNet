using ArchTemplateDotNet.Application.Abstractions;

namespace ArchTemplateDotNet.Application.Products.Commands.UpdateProductPrice;

public sealed record UpdateProductPriceCommand(
    Guid ProductId,
    decimal NewPrice,
    string Currency) : ICommand<bool>;
