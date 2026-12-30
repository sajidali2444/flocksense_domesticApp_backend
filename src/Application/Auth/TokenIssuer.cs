using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Domain.Users;

namespace Application.Auth;

internal sealed record IssuedTokens(string AccessToken, string RefreshToken, Guid RefreshTokenId);

internal sealed class TokenIssuer(IApplicationDbContext db, ITokenProvider tokens, TimeProvider timeProvider)
{
    // The caller saves, so the new token is committed together with its other changes.
    public IssuedTokens Issue(Guid userId)
    {
        string refreshToken = tokens.CreateRefreshToken();
        var entity = new RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            TokenHash = tokens.Hash(refreshToken),
            ExpiresOn = timeProvider.GetUtcNow().UtcDateTime + AuthLimits.RefreshTokenLifetime
        };

        db.RefreshTokens.Add(entity);

        return new IssuedTokens(
            tokens.CreateAccessToken(userId, AuthLimits.AccessTokenLifetime),
            refreshToken,
            entity.Id);
    }
}
