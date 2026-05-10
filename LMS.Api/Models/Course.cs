namespace LMS.Api.Models;

public class Course
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public CourseStatus Status { get; set; }
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
    public int CreatedByUserId { get; set; }
}
