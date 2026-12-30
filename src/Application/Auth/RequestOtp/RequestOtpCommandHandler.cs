using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Abstractions.Notifications;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.RequestOtp;

internal sealed class RequestOtpCommandHandler(
    IApplicationDbContext db,
    ITokenProvider tokens,
    ISmsSender smsSender,
    TimeProvider timeProvider)
    : ICommandHandler<RequestOtpCommand, RequestOtpResponse>
{
    public async Task<Result<RequestOtpResponse>> Handle(RequestOtpCommand command, CancellationToken cancellationToken)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        DateTime hourAgo = now.AddHours(-1);

        List<DateTime> recent = await db.OtpCodes
            .Where(o => o.PhoneNumber == command.PhoneNumber && o.CreatedOn > hourAgo)
            .Select(o => o.CreatedOn)
            .ToListAsync(cancellationToken);

        if (recent.Exists(createdOn => createdOn > now - AuthLimits.OtpResendDelay))
        {
            return Result<RequestOtpResponse>.Failure(OtpCodeErrors.ResendTooSoon);
        }

        if (recent.Count >= AuthLimits.OtpPerHour)
        {
            return Result<RequestOtpResponse>.Failure(OtpCodeErrors.HourlyLimit);
        }

        // Only the newest code may work, otherwise each resend adds more guesses.
        await db.OtpCodes
            .Where(o => o.PhoneNumber == command.PhoneNumber && o.ConsumedOn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.ConsumedOn, now), cancellationToken);

        string code = tokens.CreateOtpCode();

        db.OtpCodes.Add(new OtpCode
        {
            Id = Guid.CreateVersion7(),
            PhoneNumber = command.PhoneNumber,
            CodeHash = tokens.Hash($"{command.PhoneNumber}:{code}"),
            CreatedOn = now,
            ExpiresOn = now + AuthLimits.OtpLifetime
        });
        await db.SaveChangesAsync(cancellationToken);

        await smsSender.SendAsync(command.PhoneNumber, $"Your login code is {code}", cancellationToken);

        return Result<RequestOtpResponse>.Success(
            new RequestOtpResponse((int)AuthLimits.OtpLifetime.TotalSeconds));
    }
}
