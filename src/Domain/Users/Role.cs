using SharedKernel;

namespace Domain.Users;

public sealed class Role : Entity
{
    public string Name { get; set; } = string.Empty;
}
