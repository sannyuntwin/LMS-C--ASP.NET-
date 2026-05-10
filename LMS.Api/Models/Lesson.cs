namespace LMS.Api.Models;

public class Lesson
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int OrderNumber { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsPreview { get; set; }
    public string Content { get; set; } = string.Empty;

    public Course? Course { get; set; }
    public ICollection<Quiz> Quizzes { get; set; } = new List<Quiz>();
}
