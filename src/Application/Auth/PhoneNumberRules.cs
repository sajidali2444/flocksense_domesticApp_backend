using FluentValidation;

namespace Application.Auth;

internal static class PhoneNumberRules
{
    public static IRuleBuilderOptions<T, string> PhoneNumber<T>(this IRuleBuilder<T, string> rule) =>
        rule.NotEmpty()
            .Matches(@"^\+[1-9][0-9]{7,14}$")
            .WithMessage("Phone number must be in international format, for example +923001234567.");
}
