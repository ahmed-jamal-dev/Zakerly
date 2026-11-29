namespace Zakerly.Domain.Entities;
using Zakerly.Domain.Enums;
using Zakerly.Domain.Entities.Authorization;

public class User : BaseEntity
{
    public string FullName { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    // Legacy role - kept for backward compatibility during migration
    public UserRole Role { get; private set; }

    // New authorization fields
    public bool IsActive { get; private set; } = true;
    public int PermissionVersion { get; private set; } = 1;
    public DateTime? DeactivatedAt { get; private set; }

    // Navigation Properties
    public ICollection<Course> Courses { get; private set; } = [];

    public ICollection<Enrollment> Enrollments { get; private set; } = [];

    public ICollection<Submission> Submissions { get; private set; } = [];

    // Authorization navigation properties
    public ICollection<UserPlatformRole> PlatformRoles { get; private set; } = [];
    public ICollection<UserPermission> Permissions { get; private set; } = [];
    public ICollection<CourseMembership> CourseMemberships { get; private set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];
    public ICollection<AuditLog> ActorAuditLogs { get; private set; } = [];
    public ICollection<AuditLog> TargetAuditLogs { get; private set; } = [];

    private User()
    {
    }

    public User(string fullName, string email, string passwordHash, UserRole role)
    {
        FullName = fullName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateProfile(string fullName, string email)
    {
        FullName = fullName;
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        DeactivatedAt = null;
        IncrementPermissionVersion();
    }

    public void Deactivate()
    {
        IsActive = false;
        DeactivatedAt = DateTime.UtcNow;
        IncrementPermissionVersion();
    }

    public void IncrementPermissionVersion()
    {
        PermissionVersion++;
        UpdatedAt = DateTime.UtcNow;
    }
}
