namespace Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Common;

public class PlatformRole : IntBaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public bool IsSystemRole { get; private set; }

    private PlatformRole() { }

    public PlatformRole(int id, string name, string description, bool isSystemRole = true)
    {
        Id = id;
        Name = name;
        Description = description;
        IsSystemRole = isSystemRole;
        CreatedAt = DateTime.UtcNow;
    }

    // Constructor for EF Core seed data with deterministic CreatedAt
    public PlatformRole(int id, string name, string description, bool isSystemRole, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        IsSystemRole = isSystemRole;
        CreatedAt = createdAt;
    }

    public void UpdateDescription(string description)
    {
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }
}