using Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;
using TickerQ.Utilities.Base;

namespace Infrastructure.Jobs;

public sealed class RefreshTokenCleanupJob(IApplicationDbContext db, TimeProvider timeProvider)
{
    public const string Name = "refresh-tokens.cleanup";
    public const string Schedule = "0 0 3 * * *";

    [TickerFunction(Name)]
    public async Task RunAsync(TickerFunctionContext context, CancellationToken cancellationToken)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;

        await db.RefreshTokens.Where(t => t.ExpiresOn < now).ExecuteDeleteAsync(cancellationToken);
        await db.OtpCodes.Where(o => o.CreatedOn < now.AddDays(-1)).ExecuteDeleteAsync(cancellationToken);
    }
}
