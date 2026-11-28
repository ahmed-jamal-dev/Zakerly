using Microsoft.EntityFrameworkCore;
using Zakerly.Domain.Entities;
using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Infrastructure.Persistence;

public class ZakerlyDbContext : DbContext
{
    public ZakerlyDbContext(DbContextOptions<ZakerlyDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Course> Courses => Set<Course>();

    public DbSet<Lesson> Lessons => Set<Lesson>();

    public DbSet<Resource> Resources => Set<Resource>();

    public DbSet<Assignment> Assignments => Set<Assignment>();

    public DbSet<Submission> Submissions => Set<Submission>();

    public DbSet<Enrollment> Enrollments => Set<Enrollment>();

    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();

    public DbSet<Notification> Notifications => Set<Notification>();

    // Authorization entities
    public DbSet<PlatformRole> PlatformRoles => Set<PlatformRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserPlatformRole> UserPlatformRoles => Set<UserPlatformRole>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<CourseRole> CourseRoles => Set<CourseRole>();
    public DbSet<CourseMembership> CourseMemberships => Set<CourseMembership>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ZakerlyDbContext).Assembly);

        // Global query filter for soft delete - exclude archived courses by default
        modelBuilder.Entity<Course>()
            .HasQueryFilter(c => !c.IsArchived);

        base.OnModelCreating(modelBuilder);
    }
}