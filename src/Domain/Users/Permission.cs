using SharedKernel;

namespace Domain.Users;

public sealed class Permission : Entity
{
    public string Name { get; set; } = string.Empty;
}
