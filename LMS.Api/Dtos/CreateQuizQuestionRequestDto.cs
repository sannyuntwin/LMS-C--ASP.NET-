namespace LMS.Api.Dtos;

public class CreateQuizQuestionRequestDto
{
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "MultipleChoice";
    public int Points { get; set; } = 1;
    public int Order { get; set; }
    public List<CreateQuizOptionRequestDto> Options { get; set; } = new();
}

public class CreateQuizOptionRequestDto
{
    public string OptionText { get; set; } = string.Empty;
    public bool IsCorrect { get; set; }
    public int Order { get; set; }
}
