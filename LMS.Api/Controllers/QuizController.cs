using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api")]
public class QuizController(IQuizService quizService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly IQuizService _quizService = quizService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    #region Instructor Endpoints

    [HttpPost("instructor/lessons/{lessonId}/quizzes")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<QuizDto>>> CreateQuiz(int lessonId, [FromBody] CreateQuizRequestDto request)
    {
        var result = await _quizService.CreateQuizAsync(lessonId, request);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPut("instructor/quizzes/{quizId}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<QuizDto>>> UpdateQuiz(int quizId, [FromBody] CreateQuizRequestDto request)
    {
        var result = await _quizService.UpdateQuizAsync(quizId, request);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpDelete("instructor/quizzes/{quizId}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<bool>>> DeleteQuiz(int quizId)
    {
        var result = await _quizService.DeleteQuizAsync(quizId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("instructor/quizzes/{quizId}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<QuizDto>>> GetQuizById(int quizId)
    {
        var result = await _quizService.GetQuizByIdAsync(quizId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("instructor/lessons/{lessonId}/quizzes")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<List<QuizDto>>>> GetQuizzesByLesson(int lessonId)
    {
        var result = await _quizService.GetQuizzesByLessonAsync(lessonId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("instructor/quizzes/{quizId}/questions")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<QuizQuestionDto>>> AddQuestion(int quizId, [FromBody] CreateQuizQuestionRequestDto request)
    {
        var result = await _quizService.AddQuestionAsync(quizId, request);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPut("instructor/questions/{questionId}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<QuizQuestionDto>>> UpdateQuestion(int questionId, [FromBody] CreateQuizQuestionRequestDto request)
    {
        var result = await _quizService.UpdateQuestionAsync(questionId, request);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpDelete("instructor/questions/{questionId}")]
    [Authorize(Roles = "Instructor,Admin")]
    public async Task<ActionResult<ApiResult<bool>>> DeleteQuestion(int questionId)
    {
        var result = await _quizService.DeleteQuestionAsync(questionId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    #endregion

    #region Student Endpoints

    [HttpGet("lessons/{lessonId}/quiz")]
    [Authorize]
    public async Task<ActionResult<ApiResult<QuizDto>>> GetQuizForStudent(int lessonId)
    {
        var result = await _quizService.GetQuizForStudentAsync(lessonId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("quizzes/{quizId}/start")]
    [Authorize]
    public async Task<ActionResult<ApiResult<QuizAttemptDto>>> StartQuiz(int quizId)
    {
        var result = await _quizService.StartQuizAttemptAsync(quizId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("quizzes/{quizId}/submit")]
    [Authorize]
    public async Task<ActionResult<ApiResult<QuizResultDto>>> SubmitQuiz(int quizId, [FromBody] SubmitQuizRequestDto request)
    {
        var result = await _quizService.SubmitQuizAsync(quizId, request);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("quizzes/{quizId}/attempts")]
    [Authorize]
    public async Task<ActionResult<ApiResult<List<QuizAttemptDto>>>> GetQuizAttempts(int quizId)
    {
        var result = await _quizService.GetQuizAttemptsAsync(quizId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("attempts/{attemptId}")]
    [Authorize]
    public async Task<ActionResult<ApiResult<QuizAttemptDto>>> GetAttemptById(int attemptId)
    {
        var result = await _quizService.GetAttemptByIdAsync(attemptId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    #endregion
}
