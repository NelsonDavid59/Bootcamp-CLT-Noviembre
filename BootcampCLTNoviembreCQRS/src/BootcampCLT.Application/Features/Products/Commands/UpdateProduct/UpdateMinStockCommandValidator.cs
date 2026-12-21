using FluentValidation;

namespace BootcampCLT.Application.Features.Products.Commands.UpdateProduct;

sealed class UpdateMinStockCommandValidator : AbstractValidator<UpdateMinStockCommand>
{
    public UpdateMinStockCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.NewQuantity).GreaterThan(0);
        //RuleFor(x => x.NewQuantity).ValidStock(settings.MinimumStock);
    }
}