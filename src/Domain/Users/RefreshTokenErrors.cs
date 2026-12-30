using SharedKernel;

namespace Domain.Users;

public static class RefreshTokenErrors
{
    public static readonly Error Invalid =
        Error.Unauthorized("RefreshToken.Invalid", "The refresh token is not valid. Sign in again.");
}
