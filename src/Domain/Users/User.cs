using SharedKernel;

namespace Domain.Users;

public sealed class User : AuditableEntity, ISoftDeletable
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedOn { get; set; }
}
