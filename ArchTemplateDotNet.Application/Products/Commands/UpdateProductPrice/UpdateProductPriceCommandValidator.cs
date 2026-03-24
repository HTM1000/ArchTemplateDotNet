using FluentValidation;

namespace ArchTemplateDotNet.Application.Products.Commands.UpdateProductPrice;

public sealed class UpdateProductPriceCommandValidator : AbstractValidator<UpdateProductPriceCommand>
{
    public UpdateProductPriceCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("O Id do produto é obrigatório.");

        RuleFor(x => x.NewPrice)
            .GreaterThanOrEqualTo(0).WithMessage("O novo preço não pode ser negativo.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("A moeda é obrigatória.")
            .Length(3).WithMessage("A moeda deve ter 3 caracteres (ex: BRL, USD).");
    }
}
