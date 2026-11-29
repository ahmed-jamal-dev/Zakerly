namespace Zakerly.Domain.Entities.Authorization;

public class UserPlatformRole : BaseEntity
{
    public Guid UserId { get; private set; }
    public int PlatformRoleId { get; private set; }
    public Guid AssignedByUserId { get; private set; }

    public User User { get; private set; } = null!;
    public PlatformRole PlatformRole { get; private set; } = null!;
    public User AssignedByUser { get; private set; } = null!;

    private UserPlatformRole() { }

    public UserPlatformRole(Guid userId, int platformRoleId, Guid assignedByUserId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        PlatformRoleId = platformRoleId;
        AssignedByUserId = assignedByUserId;
        CreatedAt = DateTime.UtcNow;
    }
}