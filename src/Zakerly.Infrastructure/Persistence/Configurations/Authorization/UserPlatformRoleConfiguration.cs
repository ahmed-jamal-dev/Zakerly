using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class UserPlatformRoleConfiguration : IEntityTypeConfiguration<UserPlatformRole>
{
    public void Configure(EntityTypeBuilder<UserPlatformRole> builder)
    {
        builder.ToTable("UserPlatformRoles");

        builder.HasKey(x => new { x.UserId, x.PlatformRoleId });

        builder.Ignore(x => x.Id);

        builder.HasOne(x => x.User)
            .WithMany(u => u.PlatformRoles)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.PlatformRole)
            .WithMany()
            .HasForeignKey(x => x.PlatformRoleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AssignedByUser)
            .WithMany()
            .HasForeignKey(x => x.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.AssignedByUserId);
    }
}