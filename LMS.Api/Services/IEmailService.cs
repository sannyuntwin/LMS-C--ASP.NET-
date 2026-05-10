using LMS.Api.Dtos;

namespace LMS.Api.Services;

public interface IEmailService
{
    Task<ApiResult<bool>> SendEmailAsync(EmailRequestDto emailRequest);
    Task<ApiResult<bool>> SendWelcomeEmailAsync(string toEmail, string userName);
    Task<ApiResult<bool>> SendEnrollmentConfirmationEmailAsync(string toEmail, string userName, string courseTitle);
    Task<ApiResult<bool>> SendCertificateEarnedEmailAsync(string toEmail, string userName, string courseTitle, string certificateNumber);
    string GenerateEmailTemplate(string templateName, Dictionary<string, string> variables);
    bool IsConfigured();
}
