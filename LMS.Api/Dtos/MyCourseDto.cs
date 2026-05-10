namespace LMS.Api.Dtos;

public class MyCourseDto
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int LessonCount { get; set; }
    public int EnrollmentCount { get; set; }
    public int CompletedLessons { get; set; }
    public int TotalLessons { get; set; }
    public int ProgressPercentage { get; set; }
}
