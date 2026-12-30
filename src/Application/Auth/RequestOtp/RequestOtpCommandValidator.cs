using FluentValidation;

namespace Application.Auth.RequestOtp;

internal sealed class RequestOtpCommandValidator : AbstractValidator<RequestOtpCommand>
{
    public RequestOtpCommandValidator() => RuleFor(c => c.PhoneNumber).PhoneNumber();
}
