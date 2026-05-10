namespace LMS.Api.Dtos;

public class SubmitQuizRequestDto
{
    public List<QuizAnswerRequestDto> Answers { get; set; } = new();
}

public class QuizAnswerRequestDto
{
    public string QuestionId { get; set; } = string.Empty;
    public int? SelectedOptionId { get; set; }
    public string TextAnswer { get; set; } = string.Empty;
}
