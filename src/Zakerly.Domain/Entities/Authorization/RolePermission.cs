namespace Zakerly.Domain.Entities.Authorization;

public class RolePermission : BaseEntity
{
    public int PlatformRoleId { get; private set; }
    public Guid PermissionId { get; private set; }

    public PlatformRole PlatformRole { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;

    private RolePermission() { }

    public RolePermission(int platformRoleId, Guid permissionId)
    {
        Id = Guid.NewGuid();
        PlatformRoleId = platformRoleId;
        PermissionId = permissionId;
        CreatedAt = DateTime.UtcNow;
    }
}