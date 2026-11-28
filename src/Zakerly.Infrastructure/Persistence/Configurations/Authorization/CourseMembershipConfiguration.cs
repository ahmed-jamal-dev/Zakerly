using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class CourseMembershipConfiguration : IEntityTypeConfiguration<CourseMembership>
{
    public void Configure(EntityTypeBuilder<CourseMembership> builder)
    {
        builder.ToTable("CourseMemberships");

        builder.HasKey(x => new { x.UserId, x.CourseId });

        builder.Ignore(x => x.Id);

        builder.HasOne(x => x.User)
            .WithMany(u => u.CourseMemberships)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Course)
            .WithMany()
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.CourseRole)
            .WithMany()
            .HasForeignKey(x => x.CourseRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.EnrolledByUser)
            .WithMany()
            .HasForeignKey(x => x.EnrolledByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(x => x.CourseId);
        builder.HasIndex(x => x.EnrolledByUserId);
    }
}