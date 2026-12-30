using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Auth.Logout;

internal sealed class LogoutCommandHandler(IApplicationDbContext db, ITokenProvider tokens, TimeProvider timeProvider)
    : ICommandHandler<LogoutCommand, bool>
{
    public async Task<Result<bool>> Handle(LogoutCommand command, CancellationToken cancellationToken)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;
        string hash = tokens.Hash(command.RefreshToken);

        await db.RefreshTokens
            .Where(t => t.TokenHash == hash && t.RevokedOn == null)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedOn, now), cancellationToken);

        return Result<bool>.Success(true);
    }
}
