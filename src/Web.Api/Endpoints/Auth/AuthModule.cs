using Application.Abstractions.Messaging;
using Application.Auth.Logout;
using Application.Auth.Refresh;
using Application.Auth.RequestOtp;
using Application.Auth.VerifyOtp;
using Carter;
using Web.Api.Infrastructure;

namespace Web.Api.Endpoints.Auth;

public sealed class AuthModule : ICarterModule
{
    public const string RateLimitPolicy = "auth";

    public void AddRoutes(IEndpointRouteBuilder app)
    {
        var group = app.NewVersionedApi("Auth")
            .MapGroup("/api/v{version:apiVersion}/auth")
            .HasApiVersion(1)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicy);

        group.MapPost("/otp/request", async (
            RequestOtpCommand command,
            ICommandHandler<RequestOtpCommand, RequestOtpResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(command, cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : CustomResults.Problem(result.Error);
        });

        group.MapPost("/otp/verify", async (
            VerifyOtpCommand command,
            ICommandHandler<VerifyOtpCommand, VerifyOtpResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(command, cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : CustomResults.Problem(result.Error);
        });

        group.MapPost("/refresh", async (
            RefreshCommand command,
            ICommandHandler<RefreshCommand, RefreshResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(command, cancellationToken);

            return result.IsSuccess ? Results.Ok(result.Value) : CustomResults.Problem(result.Error);
        });

        group.MapPost("/logout", async (
            LogoutCommand command,
            ICommandHandler<LogoutCommand, bool> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.Handle(command, cancellationToken);

            return result.IsSuccess ? Results.NoContent() : CustomResults.Problem(result.Error);
        });
    }
}
