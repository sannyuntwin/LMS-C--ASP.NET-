using LMS.Api.Dtos;
using LMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LMS.Api.Controllers;

[ApiController]
[Route("api")]
public class CertificateController(ICertificateService certificateService, ICurrentUserService currentUserService) : ControllerBase
{
    private readonly ICertificateService _certificateService = certificateService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet("my-certificates")]
    [Authorize]
    public async Task<ActionResult<ApiResult<List<CourseCertificateDto>>>> GetMyCertificates()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<List<CourseCertificateDto>>.Fail("User is not authenticated"));
        }

        var result = await _certificateService.GetUserCertificatesAsync(_currentUserService.UserId.Value);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("certificates/{certificateId}")]
    [Authorize]
    public async Task<ActionResult<ApiResult<CourseCertificateDto>>> GetCertificate(int certificateId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<CourseCertificateDto>.Fail("User is not authenticated"));
        }

        var result = await _certificateService.GetCertificateByIdAsync(certificateId);
        if (result.Success)
        {
            // Verify the certificate belongs to the current user
            var certificate = result.Data;
            if (certificate.UserId != _currentUserService.UserId.Value.ToString())
            {
                return Forbid();
            }
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("certificates/{certificateId}/pdf")]
    [Authorize]
    public async Task<IActionResult> GetCertificatePdf(int certificateId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized();
        }

        var certificateResult = await _certificateService.GetCertificateByIdAsync(certificateId);
        if (!certificateResult.Success)
        {
            return BadRequest(certificateResult.Message);
        }

        // Verify the certificate belongs to the current user
        var certificate = certificateResult.Data;
        if (certificate.UserId != _currentUserService.UserId.Value.ToString())
        {
            return Forbid();
        }

        var pdfResult = await _certificateService.GetCertificatePdfAsync(certificateId);
        if (!pdfResult.Success)
        {
            return BadRequest(pdfResult.Message);
        }

        var filePath = pdfResult.Data;
        var fileName = $"{certificate.CertificateNumber}.pdf";
        var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);

        return File(fileBytes, "application/pdf", fileName);
    }

    [HttpPost("courses/{courseId}/generate-certificate")]
    [Authorize]
    public async Task<ActionResult<ApiResult<CourseCertificateDto>>> GenerateCertificate(int courseId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<CourseCertificateDto>.Fail("User is not authenticated"));
        }

        var result = await _certificateService.GenerateCertificateAsync(_currentUserService.UserId.Value, courseId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpPost("courses/{courseId}/check-certificate")]
    [Authorize]
    public async Task<ActionResult<ApiResult<bool>>> CheckAndGenerateCertificate(int courseId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<bool>.Fail("User is not authenticated"));
        }

        var result = await _certificateService.CheckAndGenerateCertificateAsync(_currentUserService.UserId.Value, courseId);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("certificates/validate/{certificateNumber}")]
    public async Task<ActionResult<ApiResult<CertificateValidationDto>>> ValidateCertificate(string certificateNumber)
    {
        var result = await _certificateService.ValidateCertificateAsync(certificateNumber);
        if (result.Success)
        {
            return Ok(result);
        }
        return BadRequest(result);
    }

    [HttpGet("courses/{courseId}/completion-status")]
    [Authorize]
    public async Task<ActionResult<ApiResult<bool>>> GetCourseCompletionStatus(int courseId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return Unauthorized(ApiResult<bool>.Fail("User is not authenticated"));
        }

        var isCompleted = await _certificateService.IsCourseCompletedAsync(_currentUserService.UserId.Value, courseId);
        return Ok(ApiResult<bool>.Ok(isCompleted));
    }
}
