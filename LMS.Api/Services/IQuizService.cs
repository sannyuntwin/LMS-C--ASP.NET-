using LMS.Api.Dtos;

namespace LMS.Api.Services;

public interface IQuizService
{
    // Instructor methods
    Task<ApiResult<QuizDto>> CreateQuizAsync(int lessonId, CreateQuizRequestDto request);
    Task<ApiResult<QuizDto>> UpdateQuizAsync(int quizId, CreateQuizRequestDto request);
    Task<ApiResult<bool>> DeleteQuizAsync(int quizId);
    Task<ApiResult<QuizDto>> GetQuizByIdAsync(int quizId);
    Task<ApiResult<List<QuizDto>>> GetQuizzesByLessonAsync(int lessonId);
    
    Task<ApiResult<QuizQuestionDto>> AddQuestionAsync(int quizId, CreateQuizQuestionRequestDto request);
    Task<ApiResult<QuizQuestionDto>> UpdateQuestionAsync(int questionId, CreateQuizQuestionRequestDto request);
    Task<ApiResult<bool>> DeleteQuestionAsync(int questionId);
    
    // Student methods
    Task<ApiResult<QuizDto>> GetQuizForStudentAsync(int lessonId);
    Task<ApiResult<QuizAttemptDto>> StartQuizAttemptAsync(int quizId);
    Task<ApiResult<QuizResultDto>> SubmitQuizAsync(int quizId, SubmitQuizRequestDto request);
    Task<ApiResult<List<QuizAttemptDto>>> GetQuizAttemptsAsync(int quizId);
    Task<ApiResult<QuizAttemptDto>> GetAttemptByIdAsync(int attemptId);
}
