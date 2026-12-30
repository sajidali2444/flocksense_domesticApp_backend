namespace Application.Auth.VerifyOtp;

public sealed record VerifyOtpResponse(string AccessToken, string RefreshToken, bool IsNewUser);
