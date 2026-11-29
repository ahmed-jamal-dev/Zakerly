using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence.Configurations.Authorization;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(x => x.TokenHash)
            .IsRequired();

        builder.Property(x => x.ExpiresAt)
            .IsRequired();

        builder.Property(x => x.PermissionVersion)
            .IsRequired();

        builder.HasIndex(x => new { x.UserId, x.RevokedAt })
            .HasFilter("\"RevokedAt\" IS NULL");

        builder.HasIndex(x => x.TokenHash)
            .HasFilter("\"RevokedAt\" IS NULL");
    }
}