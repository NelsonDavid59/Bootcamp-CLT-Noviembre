using BootcampCLT.Application.Features.Commands.CreateProduct;
using FluentValidation;

namespace BootcampCLT.Application.Features.Products.Commands;

sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).ValidName();
        RuleFor(x => x.Description).ValidDescription();
        RuleFor(x => x.Price).ValidPrice();
       // RuleFor(x => x.Stock).ValidStock(settings.MinimumStock);
    }
}