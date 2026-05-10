namespace LMS.Api.Models;

public class LessonResource
{
    public int Id { get; set; }
    public int LessonId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string OriginalFileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime UploadedAt { get; set; }

    // Navigation property
    public Lesson Lesson { get; set; } = null!;
}
