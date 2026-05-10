namespace LMS.Api.Dtos;

public class QuizAttemptDto
{
    public string Id { get; set; } = string.Empty;
    public string QuizId { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int Score { get; set; }
    public int TotalPoints { get; set; }
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public string Status { get; set; } = string.Empty;
    public int AttemptNumber { get; set; }
    public List<QuizAnswerDto> Answers { get; set; } = new();
}

public class QuizAnswerDto
{
    public string QuestionId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string? SelectedOptionId { get; set; }
    public string SelectedOptionText { get; set; } = string.Empty;
    public string TextAnswer { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int PointsEarned { get; set; }
    public int PointsPossible { get; set; }
}

public class QuizAttemptSummaryDto
{
    public string Id { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CompletedAt { get; set; }
}
