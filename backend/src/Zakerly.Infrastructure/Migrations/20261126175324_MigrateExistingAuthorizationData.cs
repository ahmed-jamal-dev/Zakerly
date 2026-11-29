using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zakerly.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MigrateExistingAuthorizationData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Assign PlatformRole.Admin (Id=2) to existing Admin users
            migrationBuilder.Sql(@"
                INSERT INTO ""UserPlatformRoles"" (""UserId"", ""PlatformRoleId"", ""CreatedAt"", ""AssignedByUserId"")
                SELECT ""Id"", 2, ""CreatedAt"", ""Id""
                FROM ""Users""
                WHERE ""Role"" = 3
                ON CONFLICT (""UserId"", ""PlatformRoleId"") DO NOTHING;
            ");

            // 2. Create CourseMemberships for existing Instructors (Teachers) - CourseRoleId=1
            migrationBuilder.Sql(@"
                INSERT INTO ""CourseMemberships"" (""UserId"", ""CourseId"", ""CourseRoleId"", ""CreatedAt"", ""EnrolledByUserId"")
                SELECT c.""InstructorId"", c.""Id"", 1, c.""CreatedAt"", c.""InstructorId""
                FROM ""Courses"" c
                WHERE c.""InstructorId"" IS NOT NULL
                ON CONFLICT (""UserId"", ""CourseId"") DO NOTHING;
            ");

            // 3. Create CourseMemberships for existing Enrollments (Students) - CourseRoleId=2
            migrationBuilder.Sql(@"
                INSERT INTO ""CourseMemberships"" (""UserId"", ""CourseId"", ""CourseRoleId"", ""CreatedAt"", ""EnrolledByUserId"")
                SELECT e.""StudentId"", e.""CourseId"", 2, e.""CreatedAt"", NULL
                FROM ""Enrollments"" e
                ON CONFLICT (""UserId"", ""CourseId"") DO NOTHING;
            ");

            // 4. Set default values for new User columns (if not already set by migration defaults)
            migrationBuilder.Sql(@"
                UPDATE ""Users""
                SET ""IsActive"" = true,
                    ""IsMfaEnabled"" = false,
                    ""PermissionVersion"" = 1
                WHERE ""IsActive"" IS NULL OR ""IsMfaEnabled"" IS NULL OR ""PermissionVersion"" IS NULL;
            ");

            // 5. Update timestamps for seed data
            migrationBuilder.UpdateData(
                table: "CourseRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 53, 24, 247, DateTimeKind.Utc).AddTicks(1930));

            migrationBuilder.UpdateData(
                table: "CourseRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 53, 24, 247, DateTimeKind.Utc).AddTicks(2060));

            migrationBuilder.UpdateData(
                table: "PlatformRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 53, 24, 249, DateTimeKind.Utc).AddTicks(5680));

            migrationBuilder.UpdateData(
                table: "PlatformRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 53, 24, 249, DateTimeKind.Utc).AddTicks(5680));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove migrated data
            migrationBuilder.Sql(@"
                DELETE FROM ""UserPlatformRoles"" WHERE ""PlatformRoleId"" = 2;
            ");

            migrationBuilder.Sql(@"
                DELETE FROM ""CourseMemberships"" WHERE ""CourseRoleId"" IN (1, 2);
            ");

            migrationBuilder.Sql(@"
                UPDATE ""Users""
                SET ""IsActive"" = true,
                    ""IsMfaEnabled"" = false,
                    ""PermissionVersion"" = 1;
            ");

            // Restore original timestamps
            migrationBuilder.UpdateData(
                table: "CourseRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 52, 44, 708, DateTimeKind.Utc).AddTicks(2790));

            migrationBuilder.UpdateData(
                table: "CourseRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 52, 44, 708, DateTimeKind.Utc).AddTicks(2940));

            migrationBuilder.UpdateData(
                table: "PlatformRoles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 52, 44, 711, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "PlatformRoles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 11, 26, 17, 52, 44, 711, DateTimeKind.Utc));
        }
    }
}