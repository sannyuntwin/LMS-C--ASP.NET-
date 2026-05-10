namespace LMS.Api.Dtos;

public class QuizResultDto
{
    public string AttemptId { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TotalPoints { get; set; }
    public decimal Percentage { get; set; }
    public bool IsPassed { get; set; }
    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int IncorrectAnswers { get; set; }
    public DateTime CompletedAt { get; set; }
    public List<QuizAnswerDto> Answers { get; set; } = new();
    public bool CanRetake { get; set; }
    public int AttemptsRemaining { get; set; }
}
