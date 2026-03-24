using ArchTemplateDotNet.Application.Abstractions;
using ArchTemplateDotNet.Application.Common.Interfaces;
using ArchTemplateDotNet.Domain.Interfaces;
using ArchTemplateDotNet.Domain.Products;
using ArchTemplateDotNet.Domain.Products.Interfaces;

namespace ArchTemplateDotNet.Application.Products.Commands.CreateProduct;

public sealed class CreateProductCommandHandler(
    IProductRepository repository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateProductCommand, CreateProductResponse>
{
    public async Task<CreateProductResponse> Handle(
        CreateProductCommand request,
        CancellationToken cancellationToken)
    {
        var price = Money.Create(request.Price, request.Currency);
        var product = Product.Create(request.Name, price);

        await repository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateProductResponse(
            product.Id,
            product.Name,
            product.Price.Amount,
            product.Price.Currency,
            product.IsActive);
    }
}
