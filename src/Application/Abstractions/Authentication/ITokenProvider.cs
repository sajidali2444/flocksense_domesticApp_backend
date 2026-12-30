namespace Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string CreateAccessToken(Guid userId, TimeSpan lifetime);
    string CreateRefreshToken();
    string CreateOtpCode();
    string Hash(string value);
}
