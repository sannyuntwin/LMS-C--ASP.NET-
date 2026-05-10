namespace LMS.Api.Models;

public class QuizAnswer
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public int? SelectedOptionId { get; set; } // For multiple choice
    public string TextAnswer { get; set; } = string.Empty; // For short answer
    public bool IsCorrect { get; set; }
    public int PointsEarned { get; set; }

    // Navigation properties
    public QuizAttempt Attempt { get; set; } = null!;
    public QuizQuestion Question { get; set; } = null!;
    public QuizOption? SelectedOption { get; set; }
}
