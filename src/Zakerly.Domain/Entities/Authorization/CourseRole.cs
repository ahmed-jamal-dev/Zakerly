namespace Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Common;

public class CourseRole : IntBaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private CourseRole() { }

    public CourseRole(int id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    // Constructor for EF Core seed data with deterministic CreatedAt
    public CourseRole(int id, string name, string description, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = createdAt;
    }
}