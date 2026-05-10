using LMS.Api.Dtos;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace LMS.Api.Services;

public class EmailService(IOptions<SmtpSettingsDto> smtpSettings) : IEmailService
{
    private readonly SmtpSettingsDto _smtpSettings = smtpSettings.Value;

    public async Task<ApiResult<bool>> SendEmailAsync(EmailRequestDto emailRequest)
    {
        try
        {
            if (!IsConfigured())
            {
                return ApiResult<bool>.Fail("Email service is not configured");
            }

            var email = new MimeMessage();
            email.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));
            email.To.Add(MailboxAddress.Parse(emailRequest.To));
            email.Subject = emailRequest.Subject;

            email.Body = new TextPart(emailRequest.IsHtml ? TextFormat.Html : TextFormat.Plain)
            {
                Text = emailRequest.Body
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, SecureSocketOptions.StartTlsWhenAvailable);
            await smtp.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            return ApiResult<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Failed to send email: {ex.Message}");
        }
    }

    public async Task<ApiResult<bool>> SendWelcomeEmailAsync(string toEmail, string userName)
    {
        var subject = "Welcome to LMS - Your Learning Journey Begins!";
        var body = GenerateEmailTemplate("welcome", new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["LoginUrl"] = "https://lms.example.com/login"
        });

        var emailRequest = new EmailRequestDto
        {
            To = toEmail,
            Subject = subject,
            Body = body,
            IsHtml = true
        };

        return await SendEmailAsync(emailRequest);
    }

    public async Task<ApiResult<bool>> SendEnrollmentConfirmationEmailAsync(string toEmail, string userName, string courseTitle)
    {
        var subject = $"Enrollment Confirmed - {courseTitle}";
        var body = GenerateEmailTemplate("enrollment", new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["CourseTitle"] = courseTitle,
            ["CourseUrl"] = $"https://lms.example.com/courses"
        });

        var emailRequest = new EmailRequestDto
        {
            To = toEmail,
            Subject = subject,
            Body = body,
            IsHtml = true
        };

        return await SendEmailAsync(emailRequest);
    }

    public async Task<ApiResult<bool>> SendCertificateEarnedEmailAsync(string toEmail, string userName, string courseTitle, string certificateNumber)
    {
        var subject = $"🎉 Certificate Earned - {courseTitle}";
        var body = GenerateEmailTemplate("certificate", new Dictionary<string, string>
        {
            ["UserName"] = userName,
            ["CourseTitle"] = courseTitle,
            ["CertificateNumber"] = certificateNumber,
            ["CertificatesUrl"] = "https://lms.example.com/my-certificates"
        });

        var emailRequest = new EmailRequestDto
        {
            To = toEmail,
            Subject = subject,
            Body = body,
            IsHtml = true
        };

        return await SendEmailAsync(emailRequest);
    }

    public string GenerateEmailTemplate(string templateName, Dictionary<string, string> variables)
    {
        var templates = new Dictionary<string, string>
        {
            ["welcome"] = @"
                <html>
                <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px; margin-bottom: 30px;'>
                        <h1 style='margin: 0; font-size: 2.5em;'>Welcome to LMS! 🎓</h1>
                        <p style='margin: 10px 0 0; font-size: 1.2em; opacity: 0.9;'>Your learning journey begins now</p>
                    </div>
                    
                    <div style='background: #f8f9fa; padding: 30px; border-radius: 10px; margin-bottom: 30px;'>
                        <h2 style='color: #333; margin-top: 0;'>Hello {{UserName}},</h2>
                        <p style='color: #666; line-height: 1.6;'>Welcome to our Learning Management System! We're excited to have you join our community of learners.</p>
                        <p style='color: #666; line-height: 1.6;'>You can now explore our courses, track your progress, and achieve your learning goals.</p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{{LoginUrl}}' style='background: #667eea; color: white; padding: 15px 30px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>Get Started</a>
                        </div>
                    </div>
                    
                    <div style='text-align: center; color: #999; font-size: 0.9em;'>
                        <p>Best regards,<br>The LMS Team</p>
                    </div>
                </body>
                </html>",
            
            ["enrollment"] = @"
                <html>
                <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <div style='background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; border-radius: 10px; margin-bottom: 30px;'>
                        <h1 style='margin: 0; font-size: 2.5em;'>Enrollment Confirmed! ✅</h1>
                        <p style='margin: 10px 0 0; font-size: 1.2em; opacity: 0.9;'>You're all set to start learning</p>
                    </div>
                    
                    <div style='background: #f8f9fa; padding: 30px; border-radius: 10px; margin-bottom: 30px;'>
                        <h2 style='color: #333; margin-top: 0;'>Hi {{UserName}},</h2>
                        <p style='color: #666; line-height: 1.6;'>Great news! You've been successfully enrolled in <strong>{{CourseTitle}}</strong>.</p>
                        <p style='color: #666; line-height: 1.6;'>You can now access all course materials, track your progress, and complete assignments at your own pace.</p>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{{CourseUrl}}' style='background: #28a745; color: white; padding: 15px 30px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>Go to Course</a>
                        </div>
                    </div>
                    
                    <div style='text-align: center; color: #999; font-size: 0.9em;'>
                        <p>Happy learning!<br>The LMS Team</p>
                    </div>
                </body>
                </html>",
            
            ["certificate"] = @"
                <html>
                <body style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <div style='background: linear-gradient(135deg, #ffd700 0%, #ffed4e 100%); color: #333; padding: 30px; text-align: center; border-radius: 10px; margin-bottom: 30px;'>
                        <h1 style='margin: 0; font-size: 2.5em;'>🏆 Certificate Earned!</h1>
                        <p style='margin: 10px 0 0; font-size: 1.2em;'>Congratulations on your achievement</p>
                    </div>
                    
                    <div style='background: #f8f9fa; padding: 30px; border-radius: 10px; margin-bottom: 30px;'>
                        <h2 style='color: #333; margin-top: 0;'>Congratulations {{UserName}}!</h2>
                        <p style='color: #666; line-height: 1.6;'>You've successfully completed <strong>{{CourseTitle}}</strong> and earned your certificate!</p>
                        <p style='color: #666; line-height: 1.6;'>Certificate Number: <strong>{{CertificateNumber}}</strong></p>
                        
                        <div style='background: #fff; border: 2px solid #ffd700; padding: 20px; border-radius: 8px; margin: 20px 0; text-align: center;'>
                            <div style='font-size: 3em; margin-bottom: 10px;'>🎓</div>
                            <div style='font-weight: bold; color: #333;'>Certificate of Completion</div>
                        </div>
                        
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{{CertificatesUrl}}' style='background: #ffd700; color: #333; padding: 15px 30px; text-decoration: none; border-radius: 5px; font-weight: bold; display: inline-block;'>View Certificate</a>
                        </div>
                    </div>
                    
                    <div style='text-align: center; color: #999; font-size: 0.9em;'>
                        <p>Celebrate your success!<br>The LMS Team</p>
                    </div>
                </body>
                </html>"
        };

        var template = templates.GetValueOrDefault(templateName, "<p>Email template not found</p>");
        
        foreach (var variable in variables)
        {
            template = template.Replace($"{{{{{variable.Key}}}}}", variable.Value);
        }

        return template;
    }

    public bool IsConfigured()
    {
        return !string.IsNullOrEmpty(_smtpSettings.Host) &&
               !string.IsNullOrEmpty(_smtpSettings.Username) &&
               !string.IsNullOrEmpty(_smtpSettings.Password) &&
               !string.IsNullOrEmpty(_smtpSettings.FromEmail);
    }
}
