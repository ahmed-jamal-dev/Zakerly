namespace Zakerly.Domain.Entities.Authorization;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public string? ReplacedByTokenHash { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public DateTime? RevokedAt { get; private set; }
    public string? RevokedReason { get; private set; }
    public int PermissionVersion { get; private set; }

    public User User { get; private set; } = null!;

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, DateTime expiresAt, int permissionVersion)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        TokenHash = tokenHash;
        ExpiresAt = expiresAt;
        PermissionVersion = permissionVersion;
        CreatedAt = DateTime.UtcNow;
    }

    public void Revoke(string? reason = null)
    {
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkReplacedBy(string newTokenHash)
    {
        ReplacedByTokenHash = newTokenHash;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = "rotated";
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsActive => RevokedAt == null && ExpiresAt > DateTime.UtcNow;
}