using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.Refresh;

internal sealed class RefreshCommandHandler(
    IApplicationDbContext db,
    ITokenProvider tokens,
    TokenIssuer tokenIssuer,
    TimeProvider timeProvider)
    : ICommandHandler<RefreshCommand, RefreshResponse>
{
    public async Task<Result<RefreshResponse>> Handle(RefreshCommand command, CancellationToken cancellationToken)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        string hash = tokens.Hash(command.RefreshToken);

        RefreshToken? current = await db.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

        if (current is null || current.ExpiresOn <= now)
        {
            return Result<RefreshResponse>.Failure(RefreshTokenErrors.Invalid);
        }

        // A replaced token coming back means two parties hold it, so end every session.
        if (current.ReplacedById is not null)
        {
            await db.RefreshTokens
                .Where(t => t.UserId == current.UserId && t.RevokedOn == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedOn, now), cancellationToken);

            return Result<RefreshResponse>.Failure(RefreshTokenErrors.Invalid);
        }

        bool userActive = await db.Users.AnyAsync(u => u.Id == current.UserId, cancellationToken);
        if (current.RevokedOn is not null || !userActive)
        {
            return Result<RefreshResponse>.Failure(RefreshTokenErrors.Invalid);
        }

        IssuedTokens issued = tokenIssuer.Issue(current.UserId);

        int revoked = await db.RefreshTokens
            .Where(t => t.Id == current.Id && t.RevokedOn == null)
            .ExecuteUpdateAsync(
                s => s.SetProperty(t => t.RevokedOn, now)
                    .SetProperty(t => t.ReplacedById, issued.RefreshTokenId),
                cancellationToken);

        if (revoked == 0)
        {
            return Result<RefreshResponse>.Failure(RefreshTokenErrors.Invalid);
        }

        await db.SaveChangesAsync(cancellationToken);

        return Result<RefreshResponse>.Success(new RefreshResponse(issued.AccessToken, issued.RefreshToken));
    }
}
