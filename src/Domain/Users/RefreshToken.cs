using SharedKernel;

namespace Domain.Users;

public sealed class RefreshToken : Entity
{
    public Guid UserId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresOn { get; set; }
    public DateTime? RevokedOn { get; set; }
    public Guid? ReplacedById { get; set; }
}
