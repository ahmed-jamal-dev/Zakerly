using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class CourseRoleConfiguration : IEntityTypeConfiguration<CourseRole>
{
    public void Configure(EntityTypeBuilder<CourseRole> builder)
    {
        builder.ToTable("CourseRoles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        builder.HasIndex(x => x.Name)
            .IsUnique();

        // Seed data with fixed CreatedAt matching model snapshot to ensure determinism
        var baseDate = new DateTime(2026, 11, 26, 17, 53, 24, 247, DateTimeKind.Utc);
        builder.HasData(
            new CourseRole(1, "Teacher", "Course instructor", baseDate.AddTicks(1930)),
            new CourseRole(2, "Student", "Course learner", baseDate.AddTicks(2060))
        );
    }
}