using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LMS.Api.Services;

public class CertificateService(LmsDbContext dbContext, IWebHostEnvironment environment) : ICertificateService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly IWebHostEnvironment _environment = environment;

    static CertificateService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public async Task<ApiResult<bool>> CheckAndGenerateCertificateAsync(int userId, int courseId)
    {
        // Check if certificate already exists
        var existingCertificate = await _dbContext.CourseCertificates
            .FirstOrDefaultAsync(x => x.UserId == userId && x.CourseId == courseId);

        if (existingCertificate != null)
        {
            return ApiResult<bool>.Ok(true);
        }

        // Check if course is completed
        if (!await IsCourseCompletedAsync(userId, courseId))
        {
            return ApiResult<bool>.Fail("Course is not completed yet");
        }

        // Generate certificate
        var result = await GenerateCertificateAsync(userId, courseId);
        return result.Success ? ApiResult<bool>.Ok(true) : ApiResult<bool>.Fail(result.Message);
    }

    public async Task<ApiResult<CourseCertificateDto>> GetCertificateByIdAsync(int certificateId)
    {
        var certificate = await _dbContext.CourseCertificates
            .Include(x => x.User)
            .Include(x => x.Course)
            .FirstOrDefaultAsync(x => x.Id == certificateId);

        if (certificate == null)
        {
            return ApiResult<CourseCertificateDto>.Fail("Certificate not found");
        }

        return ApiResult<CourseCertificateDto>.Ok(MapToCertificateDto(certificate));
    }

    public async Task<ApiResult<List<CourseCertificateDto>>> GetUserCertificatesAsync(int userId)
    {
        var certificates = await _dbContext.CourseCertificates
            .Include(x => x.User)
            .Include(x => x.Course)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.IssuedAt)
            .ToListAsync();

        var certificateDtos = certificates.Select(MapToCertificateDto).ToList();
        return ApiResult<List<CourseCertificateDto>>.Ok(certificateDtos);
    }

    public async Task<ApiResult<CourseCertificateDto>> GenerateCertificateAsync(int userId, int courseId)
    {
        // Check if course is completed
        if (!await IsCourseCompletedAsync(userId, courseId))
        {
            return ApiResult<CourseCertificateDto>.Fail("Course is not completed yet");
        }

        // Check if certificate already exists
        var existingCertificate = await _dbContext.CourseCertificates
            .FirstOrDefaultAsync(x => x.UserId == userId && x.CourseId == courseId);

        if (existingCertificate != null)
        {
            return ApiResult<CourseCertificateDto>.Ok(MapToCertificateDto(existingCertificate));
        }

        // Get user and course details
        var user = await _dbContext.Users.FindAsync(userId);
        var course = await _dbContext.Courses.FindAsync(courseId);

        if (user == null || course == null)
        {
            return ApiResult<CourseCertificateDto>.Fail("User or course not found");
        }

        // Generate certificate number
        var certificateNumber = await GenerateCertificateNumber();

        // Generate PDF
        var pdfPath = await GenerateCertificatePdf(user, course, certificateNumber);

        // Create certificate record
        var certificate = new CourseCertificate
        {
            UserId = userId,
            CourseId = courseId,
            CertificateNumber = certificateNumber,
            PdfPath = pdfPath,
            IssuedAt = DateTime.UtcNow
        };

        _dbContext.CourseCertificates.Add(certificate);
        await _dbContext.SaveChangesAsync();

        // Reload certificate with navigation properties
        certificate = await _dbContext.CourseCertificates
            .Include(x => x.User)
            .Include(x => x.Course)
            .FirstAsync(x => x.Id == certificate.Id);

        return ApiResult<CourseCertificateDto>.Ok(MapToCertificateDto(certificate));
    }

    public async Task<ApiResult<string>> GetCertificatePdfAsync(int certificateId)
    {
        var certificate = await _dbContext.CourseCertificates
            .FirstOrDefaultAsync(x => x.Id == certificateId);

        if (certificate == null)
        {
            return ApiResult<string>.Fail("Certificate not found");
        }

        var fullPath = Path.Combine(_environment.ContentRootPath, certificate.PdfPath);
        if (!File.Exists(fullPath))
        {
            return ApiResult<string>.Fail("Certificate PDF not found");
        }

        return ApiResult<string>.Ok(fullPath);
    }

    public async Task<ApiResult<CertificateValidationDto>> ValidateCertificateAsync(string certificateNumber)
    {
        var certificate = await _dbContext.CourseCertificates
            .Include(x => x.User)
            .Include(x => x.Course)
            .FirstOrDefaultAsync(x => x.CertificateNumber == certificateNumber);

        if (certificate == null)
        {
            return ApiResult<CertificateValidationDto>.Ok(new CertificateValidationDto
            {
                CertificateNumber = certificateNumber,
                IsValid = false
            });
        }

        return ApiResult<CertificateValidationDto>.Ok(new CertificateValidationDto
        {
            CertificateNumber = certificate.CertificateNumber,
            StudentName = certificate.User.FullName,
            CourseTitle = certificate.Course.Title,
            CourseCode = certificate.Course.Code,
            IssuedAt = certificate.IssuedAt,
            IsValid = true
        });
    }

    public async Task<bool> IsCourseCompletedAsync(int userId, int courseId)
    {
        // Get all lessons for the course
        var lessons = await _dbContext.Lessons
            .Where(x => x.CourseId == courseId)
            .ToListAsync();

        if (!lessons.Any())
        {
            return false;
        }

        // Check if all lessons are completed
        var completedLessons = await _dbContext.LessonProgress
            .Where(x => x.UserId == userId && x.CourseId == courseId)
            .ToListAsync();

        var completedLessonIds = completedLessons.Select(x => x.LessonId).ToHashSet();
        var allLessonsCompleted = lessons.All(lesson => completedLessonIds.Contains(lesson.Id));

        if (!allLessonsCompleted)
        {
            return false;
        }

        // Check if all required quizzes are passed
        var quizzes = await _dbContext.Quizzes
            .Where(x => lessons.Select(l => l.Id).Contains(x.LessonId) && x.IsPublished)
            .ToListAsync();

        if (quizzes.Any())
        {
            var passedQuizzes = await _dbContext.QuizAttempts
                .Where(x => x.UserId == userId && 
                           quizzes.Select(q => q.Id).Contains(x.QuizId) && 
                           x.Status == "Completed" && 
                           x.IsPassed)
                .Select(x => x.QuizId)
                .ToListAsync();

            var allQuizzesPassed = quizzes.All(quiz => passedQuizzes.Contains(quiz.Id));
            if (!allQuizzesPassed)
            {
                return false;
            }
        }

        return true;
    }

    private async Task<string> GenerateCertificateNumber()
    {
        // Generate unique certificate number: CERT-YYYYMMDD-XXXX
        var datePrefix = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomSuffix = new Random().Next(1000, 9999);
        var certificateNumber = $"CERT-{datePrefix}-{randomSuffix}";

        // Ensure uniqueness
        var exists = await _dbContext.CourseCertificates
            .AnyAsync(x => x.CertificateNumber == certificateNumber);

        if (exists)
        {
            return await GenerateCertificateNumber(); // Recursive call with new number
        }

        return certificateNumber;
    }

    private async Task<string> GenerateCertificatePdf(User user, Course course, string certificateNumber)
    {
        var certificatesDir = Path.Combine(_environment.ContentRootPath, "Certificates");
        Directory.CreateDirectory(certificatesDir);

        var fileName = $"{certificateNumber}.pdf";
        var filePath = Path.Combine(certificatesDir, fileName);

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(20).FontFamily(Fonts.Calibri));

                page.Header()
                    .Text("Certificate of Completion")
                    .FontSize(36)
                    .FontColor(Colors.Blue.Medium)
                    .Bold()
                    .AlignCenter();

                page.Content()
                    .Column(column =>
                    {
                        column.Spacing(20);

                        column.Item().Text("This is to certify that")
                            .FontSize(16)
                            .FontColor(Colors.Grey.Darken2)
                            .AlignCenter();

                        column.Item().Text(user.FullName)
                            .FontSize(28)
                            .FontColor(Colors.Black)
                            .Bold()
                            .AlignCenter();

                        column.Item().Text("has successfully completed the course")
                            .FontSize(16)
                            .FontColor(Colors.Grey.Darken2)
                            .AlignCenter();

                        column.Item().Text(course.Title)
                            .FontSize(24)
                            .FontColor(Colors.Blue.Medium)
                            .Bold()
                            .AlignCenter();

                        column.Item().Text($"Course Code: {course.Code}")
                            .FontSize(14)
                            .FontColor(Colors.Grey.Darken1)
                            .AlignCenter();

                        column.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Date of Completion:")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken2);
                                col.Item().Text(DateTime.UtcNow.ToString("MMMM dd, yyyy"))
                                    .FontSize(14)
                                    .Bold();
                            });

                            row.RelativeItem().Column(col =>
                            {
                                col.Item().Text("Certificate Number:")
                                    .FontSize(12)
                                    .FontColor(Colors.Grey.Darken2);
                                col.Item().Text(certificateNumber)
                                    .FontSize(14)
                                    .Bold();
                            });
                        });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.UtcNow.ToString("F")).FontColor(Colors.Grey.Darken1);
                    });
            });
        });

        document.GeneratePdf(filePath);
        return $"Certificates/{fileName}";
    }

    private static CourseCertificateDto MapToCertificateDto(CourseCertificate certificate)
    {
        return new CourseCertificateDto
        {
            Id = certificate.Id.ToString(),
            UserId = certificate.UserId.ToString(),
            UserName = certificate.User.FullName,
            CourseId = certificate.CourseId.ToString(),
            CourseTitle = certificate.Course.Title,
            CourseCode = certificate.Course.Code,
            CertificateNumber = certificate.CertificateNumber,
            PdfUrl = $"/api/certificates/{certificate.Id}/pdf",
            IssuedAt = certificate.IssuedAt
        };
    }
}
