using SharedKernel;

namespace Domain.Users;

public static class OtpCodeErrors
{
    public static readonly Error Invalid =
        Error.Unauthorized("Otp.Invalid", "The code is wrong or has expired.");

    public static readonly Error ResendTooSoon =
        Error.TooManyRequests("Otp.ResendTooSoon", "Please wait a minute before requesting another code.");

    public static readonly Error HourlyLimit =
        Error.TooManyRequests("Otp.HourlyLimit", "Too many codes requested. Try again later.");
}
