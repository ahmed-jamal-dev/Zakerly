namespace Zakerly.Domain.Entities.Authorization;

public class UserPermission : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid PermissionId { get; private set; }
    public Guid? CourseId { get; private set; }
    public Guid GrantedByUserId { get; private set; }
    public DateTime? ExpiresAt { get; private set; }

    public User User { get; private set; } = null!;
    public Permission Permission { get; private set; } = null!;
    public Course? Course { get; private set; }
    public User GrantedByUser { get; private set; } = null!;

    private UserPermission() { }

    public UserPermission(Guid userId, Guid permissionId, Guid grantedByUserId, Guid? courseId = null, DateTime? expiresAt = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        PermissionId = permissionId;
        CourseId = courseId;
        GrantedByUserId = grantedByUserId;
        ExpiresAt = expiresAt;
        CreatedAt = DateTime.UtcNow;
    }

    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
}