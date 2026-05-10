using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class QuizService(LmsDbContext dbContext, ICurrentUserService currentUserService, INotificationService notificationService) : IQuizService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly ICurrentUserService _currentUserService = currentUserService;
    private readonly INotificationService _notificationService = notificationService;

    #region Instructor Methods

    public async Task<ApiResult<QuizDto>> CreateQuizAsync(int lessonId, CreateQuizRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizDto>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<QuizDto>.Fail("Access denied");
        }

        // Check if lesson exists
        var lesson = await _dbContext.Lessons.FirstOrDefaultAsync(x => x.Id == lessonId);
        if (lesson == null)
        {
            return ApiResult<QuizDto>.Fail("Lesson not found");
        }

        var quiz = new Quiz
        {
            LessonId = lessonId,
            Title = request.Title,
            Description = request.Description,
            TimeLimitMinutes = request.TimeLimitMinutes,
            PassingScore = request.PassingScore,
            MaxAttempts = request.MaxAttempts,
            IsPublished = request.IsPublished,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _dbContext.Quizzes.Add(quiz);
        await _dbContext.SaveChangesAsync();

        return ApiResult<QuizDto>.Ok(MapToQuizDto(quiz));
    }

    public async Task<ApiResult<QuizDto>> UpdateQuizAsync(int quizId, CreateQuizRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizDto>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<QuizDto>.Fail("Access denied");
        }

        var quiz = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(x => x.Id == quizId);

        if (quiz == null)
        {
            return ApiResult<QuizDto>.Fail("Quiz not found");
        }

        quiz.Title = request.Title;
        quiz.Description = request.Description;
        quiz.TimeLimitMinutes = request.TimeLimitMinutes;
        quiz.PassingScore = request.PassingScore;
        quiz.MaxAttempts = request.MaxAttempts;
        quiz.IsPublished = request.IsPublished;
        quiz.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        return ApiResult<QuizDto>.Ok(MapToQuizDto(quiz));
    }

    public async Task<ApiResult<bool>> DeleteQuizAsync(int quizId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<bool>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<bool>.Fail("Access denied");
        }

        var quiz = await _dbContext.Quizzes.FirstOrDefaultAsync(x => x.Id == quizId);
        if (quiz == null)
        {
            return ApiResult<bool>.Fail("Quiz not found");
        }

        _dbContext.Quizzes.Remove(quiz);
        await _dbContext.SaveChangesAsync();

        return ApiResult<bool>.Ok(true);
    }

    public async Task<ApiResult<QuizDto>> GetQuizByIdAsync(int quizId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizDto>.Fail("User is not authenticated");
        }

        var quiz = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(x => x.Id == quizId);

        if (quiz == null)
        {
            return ApiResult<QuizDto>.Fail("Quiz not found");
        }

        return ApiResult<QuizDto>.Ok(MapToQuizDto(quiz));
    }

    public async Task<ApiResult<List<QuizDto>>> GetQuizzesByLessonAsync(int lessonId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<List<QuizDto>>.Fail("User is not authenticated");
        }

        var quizzes = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options)
            .Where(x => x.LessonId == lessonId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();

        var quizDtos = quizzes.Select(MapToQuizDto).ToList();
        return ApiResult<List<QuizDto>>.Ok(quizDtos);
    }

    public async Task<ApiResult<QuizQuestionDto>> AddQuestionAsync(int quizId, CreateQuizQuestionRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizQuestionDto>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<QuizQuestionDto>.Fail("Access denied");
        }

        var quiz = await _dbContext.Quizzes.FirstOrDefaultAsync(x => x.Id == quizId);
        if (quiz == null)
        {
            return ApiResult<QuizQuestionDto>.Fail("Quiz not found");
        }

        var question = new QuizQuestion
        {
            QuizId = quizId,
            QuestionText = request.QuestionText,
            QuestionType = request.QuestionType,
            Points = request.Points,
            Order = request.Order,
            CreatedAt = DateTime.UtcNow
        };

        // Add options
        foreach (var optionDto in request.Options)
        {
            question.Options.Add(new QuizOption
            {
                OptionText = optionDto.OptionText,
                IsCorrect = optionDto.IsCorrect,
                Order = optionDto.Order
            });
        }

        _dbContext.QuizQuestions.Add(question);
        await _dbContext.SaveChangesAsync();

        return ApiResult<QuizQuestionDto>.Ok(MapToQuizQuestionDto(question));
    }

    public async Task<ApiResult<QuizQuestionDto>> UpdateQuestionAsync(int questionId, CreateQuizQuestionRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizQuestionDto>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<QuizQuestionDto>.Fail("Access denied");
        }

        var question = await _dbContext.QuizQuestions
            .Include(q => q.Options)
            .FirstOrDefaultAsync(x => x.Id == questionId);

        if (question == null)
        {
            return ApiResult<QuizQuestionDto>.Fail("Question not found");
        }

        question.QuestionText = request.QuestionText;
        question.QuestionType = request.QuestionType;
        question.Points = request.Points;
        question.Order = request.Order;

        // Remove existing options
        _dbContext.QuizOptions.RemoveRange(question.Options);

        // Add new options
        foreach (var optionDto in request.Options)
        {
            question.Options.Add(new QuizOption
            {
                OptionText = optionDto.OptionText,
                IsCorrect = optionDto.IsCorrect,
                Order = optionDto.Order
            });
        }

        await _dbContext.SaveChangesAsync();

        return ApiResult<QuizQuestionDto>.Ok(MapToQuizQuestionDto(question));
    }

    public async Task<ApiResult<bool>> DeleteQuestionAsync(int questionId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<bool>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<bool>.Fail("Access denied");
        }

        var question = await _dbContext.QuizQuestions.FirstOrDefaultAsync(x => x.Id == questionId);
        if (question == null)
        {
            return ApiResult<bool>.Fail("Question not found");
        }

        _dbContext.QuizQuestions.Remove(question);
        await _dbContext.SaveChangesAsync();

        return ApiResult<bool>.Ok(true);
    }

    #endregion

    #region Student Methods

    public async Task<ApiResult<QuizDto>> GetQuizForStudentAsync(int lessonId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizDto>.Fail("User is not authenticated");
        }

        var quiz = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options.OrderBy(o => o.Order))
            .Include(q => q.Attempts.Where(a => a.UserId == _currentUserService.UserId.Value))
            .Where(x => x.LessonId == lessonId && x.IsPublished)
            .FirstOrDefaultAsync();

        if (quiz == null)
        {
            return ApiResult<QuizDto>.Fail("No quiz found for this lesson");
        }

        var quizDto = MapToQuizDto(quiz);
        
        // Add latest attempt summary
        var latestAttempt = quiz.Attempts.OrderByDescending(a => a.StartedAt).FirstOrDefault();
        if (latestAttempt != null)
        {
            quizDto.LatestAttempt = new QuizAttemptSummaryDto
            {
                Id = latestAttempt.Id.ToString(),
                Percentage = latestAttempt.Percentage,
                IsPassed = latestAttempt.IsPassed,
                Status = latestAttempt.Status,
                CompletedAt = latestAttempt.CompletedAt ?? latestAttempt.StartedAt
            };
        }

        return ApiResult<QuizDto>.Ok(quizDto);
    }

    public async Task<ApiResult<QuizAttemptDto>> StartQuizAttemptAsync(int quizId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizAttemptDto>.Fail("User is not authenticated");
        }

        var quiz = await _dbContext.Quizzes
            .Include(q => q.Attempts.Where(a => a.UserId == _currentUserService.UserId.Value))
            .FirstOrDefaultAsync(x => x.Id == quizId);

        if (quiz == null)
        {
            return ApiResult<QuizAttemptDto>.Fail("Quiz not found");
        }

        if (!quiz.IsPublished)
        {
            return ApiResult<QuizAttemptDto>.Fail("Quiz is not published");
        }

        // Check max attempts
        if (quiz.MaxAttempts > 0)
        {
            var completedAttempts = quiz.Attempts.Count(a => a.Status == "Completed");
            if (completedAttempts >= quiz.MaxAttempts)
            {
                return ApiResult<QuizAttemptDto>.Fail("Maximum attempts reached");
            }
        }

        // Check for existing incomplete attempt
        var existingAttempt = quiz.Attempts.FirstOrDefault(a => a.Status == "InProgress");
        if (existingAttempt != null)
        {
            return ApiResult<QuizAttemptDto>.Ok(MapToQuizAttemptDto(existingAttempt));
        }

        // Create new attempt
        var attemptNumber = quiz.Attempts.Count + 1;
        var attempt = new QuizAttempt
        {
            QuizId = quizId,
            UserId = _currentUserService.UserId.Value,
            StartedAt = DateTime.UtcNow,
            Status = "InProgress",
            AttemptNumber = attemptNumber,
            TotalPoints = quiz.Questions.Sum(q => q.Points)
        };

        _dbContext.QuizAttempts.Add(attempt);
        await _dbContext.SaveChangesAsync();

        return ApiResult<QuizAttemptDto>.Ok(MapToQuizAttemptDto(attempt));
    }

    public async Task<ApiResult<QuizResultDto>> SubmitQuizAsync(int quizId, SubmitQuizRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizResultDto>.Fail("User is not authenticated");
        }

        var quiz = await _dbContext.Quizzes
            .Include(q => q.Questions)
            .ThenInclude(q => q.Options)
            .Include(q => q.Attempts.Where(a => a.UserId == _currentUserService.UserId.Value))
            .FirstOrDefaultAsync(x => x.Id == quizId);

        if (quiz == null)
        {
            return ApiResult<QuizResultDto>.Fail("Quiz not found");
        }

        var attempt = quiz.Attempts.FirstOrDefault(a => a.Status == "InProgress");
        if (attempt == null)
        {
            return ApiResult<QuizResultDto>.Fail("No active attempt found");
        }

        // Check time limit
        if (quiz.TimeLimitMinutes > 0)
        {
            var timeElapsed = DateTime.UtcNow - attempt.StartedAt;
            if (timeElapsed.TotalMinutes > quiz.TimeLimitMinutes)
            {
                attempt.Status = "Abandoned";
                attempt.CompletedAt = DateTime.UtcNow;
                await _dbContext.SaveChangesAsync();
                return ApiResult<QuizResultDto>.Fail("Time limit exceeded");
            }
        }

        // Process answers
        var totalScore = 0;
        var correctAnswers = 0;
        var answers = new List<QuizAnswer>();

        foreach (var answerRequest in request.Answers)
        {
            var question = quiz.Questions.FirstOrDefault(q => q.Id == int.Parse(answerRequest.QuestionId));
            if (question == null) continue;

            var answer = new QuizAnswer
            {
                AttemptId = attempt.Id,
                QuestionId = question.Id,
                SelectedOptionId = answerRequest.SelectedOptionId,
                TextAnswer = answerRequest.TextAnswer,
                PointsEarned = 0
            };

            // Check if answer is correct
            if (question.QuestionType == "MultipleChoice" && answerRequest.SelectedOptionId.HasValue)
            {
                var selectedOption = question.Options.FirstOrDefault(o => o.Id == answerRequest.SelectedOptionId.Value);
                if (selectedOption != null && selectedOption.IsCorrect)
                {
                    answer.IsCorrect = true;
                    answer.PointsEarned = question.Points;
                    totalScore += question.Points;
                    correctAnswers++;
                }
            }
            else if (question.QuestionType == "TrueFalse")
            {
                // For True/False, SelectedOptionId 1 = True, 2 = False
                var correctOption = question.Options.FirstOrDefault(o => o.IsCorrect);
                if (correctOption != null && answerRequest.SelectedOptionId == correctOption.Id)
                {
                    answer.IsCorrect = true;
                    answer.PointsEarned = question.Points;
                    totalScore += question.Points;
                    correctAnswers++;
                }
            }

            answers.Add(answer);
        }

        // Update attempt
        attempt.Score = totalScore;
        attempt.TotalPoints = quiz.Questions.Sum(q => q.Points);
        attempt.Percentage = attempt.TotalPoints > 0 ? (decimal)totalScore / attempt.TotalPoints * 100 : 0;
        attempt.IsPassed = attempt.Percentage >= quiz.PassingScore;
        attempt.Status = "Completed";
        attempt.CompletedAt = DateTime.UtcNow;

        _dbContext.QuizAnswers.AddRange(answers);
        await _dbContext.SaveChangesAsync();

        // Reload attempt with answers
        attempt = await _dbContext.QuizAttempts
            .Include(a => a.Answers)
            .ThenInclude(a => a.SelectedOption)
            .Include(a => a.Answers)
            .ThenInclude(a => a.Question)
            .FirstAsync(x => x.Id == attempt.Id);

        var canRetake = quiz.MaxAttempts == 0 || 
                       quiz.Attempts.Count(a => a.Status == "Completed") < quiz.MaxAttempts;

        var result = new QuizResultDto
        {
            AttemptId = attempt.Id.ToString(),
            Score = attempt.Score,
            TotalPoints = attempt.TotalPoints,
            Percentage = attempt.Percentage,
            IsPassed = attempt.IsPassed,
            TotalQuestions = quiz.Questions.Count,
            CorrectAnswers = correctAnswers,
            IncorrectAnswers = quiz.Questions.Count - correctAnswers,
            CompletedAt = attempt.CompletedAt ?? DateTime.UtcNow,
            Answers = attempt.Answers.Select(MapToQuizAnswerDto).ToList(),
            CanRetake = canRetake,
            AttemptsRemaining = Math.Max(0, quiz.MaxAttempts - quiz.Attempts.Count(a => a.Status == "Completed"))
        };

        // Send quiz notification if passed
        if (attempt.IsPassed)
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    // Get course title for notification
                    var lesson = await _dbContext.Lessons
                        .Include(l => l.Course)
                        .FirstOrDefaultAsync(l => l.Id == quiz.LessonId);

                    if (lesson != null)
                    {
                        await _notificationService.SendQuizPassedNotification(
                            _currentUserService.UserId!.Value, 
                            quiz.Title, 
                            lesson.Course.Title, 
                            (int)attempt.Percentage);
                    }
                }
                catch
                {
                    // Log error but don't fail the quiz submission
                }
            });
        }

        return ApiResult<QuizResultDto>.Ok(result);
    }

    public async Task<ApiResult<List<QuizAttemptDto>>> GetQuizAttemptsAsync(int quizId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<List<QuizAttemptDto>>.Fail("User is not authenticated");
        }

        var attempts = await _dbContext.QuizAttempts
            .Include(a => a.Answers)
            .Where(x => x.QuizId == quizId && x.UserId == _currentUserService.UserId.Value)
            .OrderByDescending(x => x.StartedAt)
            .ToListAsync();

        var attemptDtos = attempts.Select(MapToQuizAttemptDto).ToList();
        return ApiResult<List<QuizAttemptDto>>.Ok(attemptDtos);
    }

    public async Task<ApiResult<QuizAttemptDto>> GetAttemptByIdAsync(int attemptId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<QuizAttemptDto>.Fail("User is not authenticated");
        }

        var attempt = await _dbContext.QuizAttempts
            .Include(a => a.Answers)
            .ThenInclude(a => a.SelectedOption)
            .Include(a => a.Answers)
            .ThenInclude(a => a.Question)
            .FirstOrDefaultAsync(x => x.Id == attemptId && x.UserId == _currentUserService.UserId.Value);

        if (attempt == null)
        {
            return ApiResult<QuizAttemptDto>.Fail("Attempt not found");
        }

        return ApiResult<QuizAttemptDto>.Ok(MapToQuizAttemptDto(attempt));
    }

    #endregion

    #region Private Helper Methods

    private static QuizDto MapToQuizDto(Quiz quiz)
    {
        return new QuizDto
        {
            Id = quiz.Id.ToString(),
            LessonId = quiz.LessonId.ToString(),
            Title = quiz.Title,
            Description = quiz.Description,
            TimeLimitMinutes = quiz.TimeLimitMinutes,
            PassingScore = quiz.PassingScore,
            MaxAttempts = quiz.MaxAttempts,
            IsPublished = quiz.IsPublished,
            CreatedAt = quiz.CreatedAt,
            UpdatedAt = quiz.UpdatedAt,
            TotalQuestions = quiz.Questions?.Count ?? 0,
            TotalPoints = quiz.Questions?.Sum(q => q.Points) ?? 0
        };
    }

    private static QuizQuestionDto MapToQuizQuestionDto(QuizQuestion question)
    {
        return new QuizQuestionDto
        {
            Id = question.Id.ToString(),
            QuizId = question.QuizId.ToString(),
            QuestionText = question.QuestionText,
            QuestionType = question.QuestionType,
            Points = question.Points,
            Order = question.Order,
            Options = question.Options.Select(o => new QuizOptionDto
            {
                Id = o.Id.ToString(),
                QuestionId = o.QuestionId.ToString(),
                OptionText = o.OptionText,
                Order = o.Order
            }).OrderBy(o => o.Order).ToList()
        };
    }

    private static QuizAttemptDto MapToQuizAttemptDto(QuizAttempt attempt)
    {
        return new QuizAttemptDto
        {
            Id = attempt.Id.ToString(),
            QuizId = attempt.QuizId.ToString(),
            StartedAt = attempt.StartedAt,
            CompletedAt = attempt.CompletedAt,
            Score = attempt.Score,
            TotalPoints = attempt.TotalPoints,
            Percentage = attempt.Percentage,
            IsPassed = attempt.IsPassed,
            Status = attempt.Status,
            AttemptNumber = attempt.AttemptNumber,
            Answers = attempt.Answers.Select(MapToQuizAnswerDto).ToList()
        };
    }

    private static QuizAnswerDto MapToQuizAnswerDto(QuizAnswer answer)
    {
        return new QuizAnswerDto
        {
            QuestionId = answer.QuestionId.ToString(),
            QuestionText = answer.Question?.QuestionText ?? string.Empty,
            SelectedOptionId = answer.SelectedOptionId?.ToString(),
            SelectedOptionText = answer.SelectedOption?.OptionText ?? string.Empty,
            TextAnswer = answer.TextAnswer,
            IsCorrect = answer.IsCorrect,
            PointsEarned = answer.PointsEarned,
            PointsPossible = answer.Question?.Points ?? 0
        };
    }

    #endregion
}
