namespace LMS.Api.Models;

public class CourseCertificate
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public string CertificateNumber { get; set; } = string.Empty;
    public string PdfPath { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
