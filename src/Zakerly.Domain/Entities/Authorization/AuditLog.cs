using System.Security.Cryptography;
using System.Text;

namespace Zakerly.Domain.Entities.Authorization;

public class AuditLog : BaseEntity
{
    public Guid ActorUserId { get; private set; }
    public Guid? TargetUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? ResourceType { get; private set; }
    public Guid? ResourceId { get; private set; }
    public string? MetadataJson { get; private set; }
    public string Result { get; private set; } = string.Empty;
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string PreviousHash { get; private set; } = string.Empty;
    public string RowHash { get; private set; } = string.Empty;

    public User ActorUser { get; private set; } = null!;
    public User? TargetUser { get; private set; }

    private AuditLog() { }

    public AuditLog(
        Guid actorUserId,
        string action,
        string result,
        Guid? targetUserId = null,
        string? resourceType = null,
        Guid? resourceId = null,
        string? metadataJson = null,
        string? ipAddress = null,
        string? userAgent = null,
        string previousHash = "")
    {
        Id = Guid.NewGuid();
        ActorUserId = actorUserId;
        TargetUserId = targetUserId;
        Action = action;
        ResourceType = resourceType;
        ResourceId = resourceId;
        MetadataJson = metadataJson;
        Result = result;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        PreviousHash = previousHash;
        RowHash = string.Empty; // Will be set by service
        CreatedAt = DateTime.UtcNow;
    }

    public void ComputeRowHash()
    {
        var data = $"{Id}|{ActorUserId}|{TargetUserId}|{Action}|{ResourceType}|{ResourceId}|{MetadataJson}|{Result}|{IpAddress}|{UserAgent}|{PreviousHash}|{CreatedAt:O}";
        using var sha256 = SHA256.Create();
        var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
        RowHash = Convert.ToHexString(hash).ToLowerInvariant();
    }
}