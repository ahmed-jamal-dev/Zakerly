namespace Zakerly.Domain.Entities.Authorization;

public class Permission : BaseEntity
{
    public string Key { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string Domain { get; private set; } = string.Empty;
    public bool IsDelegable { get; private set; }
    public bool RequiresMembershipCheck { get; private set; }
    public bool RequiresOwnershipCheck { get; private set; }

    private Permission() { }

    public Permission(Guid id, string key, string description, string domain, bool isDelegable = false, bool requiresMembershipCheck = false, bool requiresOwnershipCheck = false)
    {
        Id = id;
        Key = key;
        Description = description;
        Domain = domain;
        IsDelegable = isDelegable;
        RequiresMembershipCheck = requiresMembershipCheck;
        RequiresOwnershipCheck = requiresOwnershipCheck;
        CreatedAt = DateTime.UtcNow;
    }
}