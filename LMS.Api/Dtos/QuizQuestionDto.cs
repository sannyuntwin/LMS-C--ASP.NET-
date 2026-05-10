namespace LMS.Api.Dtos;

public class QuizQuestionDto
{
    public string Id { get; set; } = string.Empty;
    public string QuizId { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public int Points { get; set; }
    public int Order { get; set; }
    public List<QuizOptionDto> Options { get; set; } = new();
}

public class QuizOptionDto
{
    public string Id { get; set; } = string.Empty;
    public string QuestionId { get; set; } = string.Empty;
    public string OptionText { get; set; } = string.Empty;
    public int Order { get; set; }
    // Note: IsCorrect is not included for student quiz taking
}
