namespace LMS.Api.Models;

public class LessonProgress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public int LessonId { get; set; }
    public DateTime CompletedAt { get; set; }

    public User? User { get; set; }
    public Course? Course { get; set; }
    public Lesson? Lesson { get; set; }
}
