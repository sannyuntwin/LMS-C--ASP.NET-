namespace LMS.Api.Dtos;

public class CreateLessonRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsPreview { get; set; }
    public string Content { get; set; } = string.Empty;
}
