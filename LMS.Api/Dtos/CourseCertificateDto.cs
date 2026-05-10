namespace LMS.Api.Dtos;

public class CourseCertificateDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string CourseId { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public string CertificateNumber { get; set; } = string.Empty;
    public string PdfUrl { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
}

public class CertificateGenerationRequestDto
{
    public int UserId { get; set; }
    public int CourseId { get; set; }
}

public class CertificateValidationDto
{
    public string CertificateNumber { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public bool IsValid { get; set; }
}
