using FluentValidation;

namespace Application.Products.Create;

internal sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    private static readonly string[] Currencies = ["PKR", "USD", "GBP", "AED"];

    public CreateProductCommandValidator()
    {
        RuleFor(c => c.EggType).IsInEnum();
        RuleFor(c => c.PricePerDozen).GreaterThan(0).PrecisionScale(18, 2, true);
        RuleFor(c => c.Currency)
            .Must(currency => Currencies.Contains(currency))
            .WithMessage($"Currency must be one of: {string.Join(", ", Currencies)}.");
        RuleFor(c => c.QuantityInDozens).GreaterThanOrEqualTo(0);
    }
}
