using SharedKernel;

namespace Domain.Users;

public sealed class UserRole : Entity
{
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
}
