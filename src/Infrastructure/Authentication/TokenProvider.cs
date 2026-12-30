using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Authentication;

internal sealed class TokenProvider(IConfiguration configuration, TimeProvider timeProvider) : ITokenProvider
{
    public string CreateAccessToken(Guid userId, TimeSpan lifetime)
    {
        DateTime now = timeProvider.GetUtcNow().UtcDateTime;

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim("sub", userId.ToString())]),
            IssuedAt = now,
            NotBefore = now,
            Expires = now + lifetime,
            Issuer = configuration["Jwt:Issuer"],
            Audience = configuration["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Key()), SecurityAlgorithms.HmacSha256)
        });
    }

    public string CreateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string CreateOtpCode() => RandomNumberGenerator.GetInt32(1_000_000).ToString("D6");

    // Keyed, because a plain hash of a 6 digit code is trivial to reverse.
    public string Hash(string value) => Convert.ToHexString(HMACSHA256.HashData(Key(), Encoding.UTF8.GetBytes(value)));

    private byte[] Key() => configuration["Jwt:SigningKey"] is { Length: >= 32 } key
        ? Encoding.UTF8.GetBytes(key)
        : throw new InvalidOperationException("Jwt:SigningKey must be at least 32 characters.");
}
