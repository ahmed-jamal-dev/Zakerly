using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.ActorUser)
            .WithMany(u => u.ActorAuditLogs)
            .HasForeignKey(x => x.ActorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TargetUser)
            .WithMany(u => u.TargetAuditLogs)
            .HasForeignKey(x => x.TargetUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(x => x.Action)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ResourceType)
            .HasMaxLength(50);

        builder.Property(x => x.MetadataJson)
            .HasColumnType("jsonb");

        builder.Property(x => x.Result)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.IpAddress)
            .HasMaxLength(45);

        builder.Property(x => x.UserAgent)
            .HasMaxLength(500);

        builder.Property(x => x.PreviousHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(x => x.RowHash)
            .IsRequired()
            .HasMaxLength(64);

        builder.HasIndex(x => x.ActorUserId);
        builder.HasIndex(x => x.TargetUserId);
        builder.HasIndex(x => x.Action);
        builder.HasIndex(x => x.CreatedAt);
    }
}