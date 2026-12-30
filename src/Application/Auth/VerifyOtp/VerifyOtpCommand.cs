using Application.Abstractions.Messaging;

namespace Application.Auth.VerifyOtp;

public sealed record VerifyOtpCommand(string PhoneNumber, string Code) : ICommand<VerifyOtpResponse>;
