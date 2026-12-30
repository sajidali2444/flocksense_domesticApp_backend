using Application.Abstractions.Messaging;

namespace Application.Auth.RequestOtp;

public sealed record RequestOtpCommand(string PhoneNumber) : ICommand<RequestOtpResponse>;
