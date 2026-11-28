using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class PlatformRoleConfiguration : IEntityTypeConfiguration<PlatformRole>
{
    public void Configure(EntityTypeBuilder<PlatformRole> builder)
    {
        builder.ToTable("PlatformRoles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.Property(x => x.IsSystemRole)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        // Seed data with fixed CreatedAt matching model snapshot to ensure determinism
        var seedDate = new DateTime(2026, 11, 26, 17, 53, 24, 249, DateTimeKind.Utc).AddTicks(5680);
        builder.HasData(
            new PlatformRole(1, "SuperAdmin", "Platform owner with ultimate authority", true, seedDate),
            new PlatformRole(2, "Admin", "Delegated platform administrator", true, seedDate)
        );
    }
}