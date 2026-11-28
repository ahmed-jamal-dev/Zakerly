using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Key)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.Domain)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.IsDelegable)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.RequiresMembershipCheck)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(x => x.RequiresOwnershipCheck)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(x => x.Key)
            .IsUnique();

        builder.HasIndex(x => x.Domain);
    }
}