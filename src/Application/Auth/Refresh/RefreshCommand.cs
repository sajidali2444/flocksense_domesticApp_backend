using Application.Abstractions.Messaging;

namespace Application.Auth.Refresh;

public sealed record RefreshCommand(string RefreshToken) : ICommand<RefreshResponse>;
