using SharedKernel;

namespace Domain.Users;

public sealed class OtpCode : Entity
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;
    public DateTime CreatedOn { get; set; }
    public DateTime ExpiresOn { get; set; }
    public int FailedAttempts { get; set; }
    public DateTime? ConsumedOn { get; set; }
}
