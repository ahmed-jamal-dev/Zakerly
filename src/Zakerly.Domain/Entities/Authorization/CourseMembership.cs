namespace Zakerly.Domain.Entities.Authorization;

public class CourseMembership : BaseEntity
{
    public Guid UserId { get; private set; }
    public Guid CourseId { get; private set; }
    public int CourseRoleId { get; private set; }
    public Guid? EnrolledByUserId { get; private set; }
    public bool IsActive { get; private set; } = true;

    public User User { get; private set; } = null!;
    public Course Course { get; private set; } = null!;
    public CourseRole CourseRole { get; private set; } = null!;
    public User? EnrolledByUser { get; private set; }

    private CourseMembership() { }

    public CourseMembership(Guid userId, Guid courseId, int courseRoleId, Guid? enrolledByUserId = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        CourseId = courseId;
        CourseRoleId = courseRoleId;
        EnrolledByUserId = enrolledByUserId;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}