using ArchTemplateDotNet.Application.Abstractions;
using ArchTemplateDotNet.Domain.Interfaces;
using ArchTemplateDotNet.Domain.Products;
using ArchTemplateDotNet.Domain.Products.Exceptions;
using ArchTemplateDotNet.Domain.Products.Interfaces;

namespace ArchTemplateDotNet.Application.Products.Commands.UpdateProductPrice;

public sealed class UpdateProductPriceCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateProductPriceCommand, bool>
{
    public async Task<bool> Handle(
        UpdateProductPriceCommand request,
        CancellationToken cancellationToken)
    {
        var product = await repository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new ProductNotFoundException(request.ProductId);

        var newPrice = Money.Create(request.NewPrice, request.Currency);
        product.UpdatePrice(newPrice);

        repository.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }
}
