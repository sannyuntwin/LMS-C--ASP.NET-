namespace LMS.Api.Dtos;

public class LessonDto
{
    public string Id { get; set; } = string.Empty;
    public string CourseId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsPreview { get; set; }
}
