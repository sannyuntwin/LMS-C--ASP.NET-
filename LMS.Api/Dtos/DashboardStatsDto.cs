namespace LMS.Api.Dtos;

public class DashboardActivityDto
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class AdminDashboardStatsDto
{
    public int TotalCourses { get; set; }
    public int TotalStudents { get; set; }
    public int CompletedLessons { get; set; }
    public List<DashboardActivityDto> RecentActivity { get; set; } = [];
}

public class InstructorDashboardStatsDto
{
    public int TotalCourses { get; set; }
    public int TotalStudents { get; set; }
    public int CompletedLessons { get; set; }
    public List<DashboardActivityDto> RecentActivity { get; set; } = [];
}

public class StudentDashboardStatsDto
{
    public int EnrolledCourses { get; set; }
    public int CompletedLessons { get; set; }
    public List<DashboardActivityDto> RecentActivity { get; set; } = [];
}
