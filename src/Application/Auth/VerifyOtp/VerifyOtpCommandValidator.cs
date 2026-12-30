using FluentValidation;

namespace Application.Auth.VerifyOtp;

internal sealed class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(c => c.PhoneNumber).PhoneNumber();
        RuleFor(c => c.Code).NotEmpty().Matches("^[0-9]{6}$").WithMessage("Code must be 6 digits.");
    }
}
