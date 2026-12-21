using FluentValidation;

namespace BootcampCLT.Application.Features.Products.Commands.UpdateProduct;

sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Description).ValidDescription();
        RuleFor(x => x.Price).ValidPrice();
        //RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
    }
}