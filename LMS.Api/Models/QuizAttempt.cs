namespace LMS.Api.Models;

public class QuizAttempt
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public int UserId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int Score { get; set; } // Points earned
    public int TotalPoints { get; set; } // Total possible points
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public string Status { get; set; } = "InProgress"; // InProgress, Completed, Abandoned
    public int AttemptNumber { get; set; } // 1, 2, 3...

    // Navigation properties
    public Quiz Quiz { get; set; } = null!;
    public User User { get; set; } = null!;
    public ICollection<QuizAnswer> Answers { get; set; } = new List<QuizAnswer>();
}
