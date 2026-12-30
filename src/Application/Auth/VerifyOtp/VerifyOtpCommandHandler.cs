using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.VerifyOtp;

internal sealed class VerifyOtpCommandHandler(
    IApplicationDbContext db,
    ITokenProvider tokens,
    TokenIssuer tokenIssuer,
    TimeProvider timeProvider)
    : ICommandHandler<VerifyOtpCommand, VerifyOtpResponse>
{
    private const string CustomerRole = "Customer";

    public async Task<Result<VerifyOtpResponse>> Handle(VerifyOtpCommand command, CancellationToken cancellationToken)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;

        OtpCode? otp = await db.OtpCodes
            .AsNoTracking()
            .Where(o => o.PhoneNumber == command.PhoneNumber && o.ConsumedOn == null && o.ExpiresOn > now)
            .OrderByDescending(o => o.CreatedOn)
            .FirstOrDefaultAsync(cancellationToken);

        if (otp is null)
        {
            return Result<VerifyOtpResponse>.Failure(OtpCodeErrors.Invalid);
        }

        // Counted in the database before comparing, so parallel guesses cannot exceed the limit.
        int counted = await db.OtpCodes
            .Where(o => o.Id == otp.Id && o.FailedAttempts < AuthLimits.OtpMaxAttempts)
            .ExecuteUpdateAsync(
                s => s.SetProperty(o => o.FailedAttempts, o => o.FailedAttempts + 1),
                cancellationToken);

        if (counted == 0 || otp.CodeHash != tokens.Hash($"{command.PhoneNumber}:{command.Code}"))
        {
            return Result<VerifyOtpResponse>.Failure(OtpCodeErrors.Invalid);
        }

        int consumed = await db.OtpCodes
            .Where(o => o.Id == otp.Id && o.ConsumedOn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.ConsumedOn, now), cancellationToken);

        if (consumed == 0)
        {
            return Result<VerifyOtpResponse>.Failure(OtpCodeErrors.Invalid);
        }

        Guid? existingUserId = await db.Users
            .Where(u => u.PhoneNumber == command.PhoneNumber)
            .Select(u => (Guid?)u.Id)
            .FirstOrDefaultAsync(cancellationToken);

        Guid userId = existingUserId ?? await RegisterCustomerAsync(command.PhoneNumber, cancellationToken);

        IssuedTokens issued = tokenIssuer.Issue(userId);
        await db.SaveChangesAsync(cancellationToken);

        return Result<VerifyOtpResponse>.Success(
            new VerifyOtpResponse(issued.AccessToken, issued.RefreshToken, existingUserId is null));
    }

    private async Task<Guid> RegisterCustomerAsync(string phoneNumber, CancellationToken cancellationToken)
    {
        Guid roleId = await db.Roles
            .Where(r => r.Name == CustomerRole)
            .Select(r => r.Id)
            .SingleAsync(cancellationToken);

        var user = new User { Id = Guid.CreateVersion7(), PhoneNumber = phoneNumber };

        db.Users.Add(user);
        db.UserRoles.Add(new UserRole { Id = Guid.CreateVersion7(), UserId = user.Id, RoleId = roleId });

        return user.Id;
    }
}
