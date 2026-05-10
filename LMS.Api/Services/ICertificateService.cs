using LMS.Api.Dtos;

namespace LMS.Api.Services;

public interface ICertificateService
{
    Task<ApiResult<bool>> CheckAndGenerateCertificateAsync(int userId, int courseId);
    Task<ApiResult<CourseCertificateDto>> GetCertificateByIdAsync(int certificateId);
    Task<ApiResult<List<CourseCertificateDto>>> GetUserCertificatesAsync(int userId);
    Task<ApiResult<CourseCertificateDto>> GenerateCertificateAsync(int userId, int courseId);
    Task<ApiResult<string>> GetCertificatePdfAsync(int certificateId);
    Task<ApiResult<CertificateValidationDto>> ValidateCertificateAsync(string certificateNumber);
    Task<bool> IsCourseCompletedAsync(int userId, int courseId);
}
