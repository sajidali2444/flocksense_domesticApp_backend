using FluentValidation;

namespace Application.Auth.Refresh;

internal sealed class RefreshCommandValidator : AbstractValidator<RefreshCommand>
{
    public RefreshCommandValidator() => RuleFor(c => c.RefreshToken).NotEmpty().MaximumLength(200);
}
