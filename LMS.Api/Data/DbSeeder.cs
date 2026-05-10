using LMS.Api.Models;
using LMS.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Data;

public static class DbSeeder
{
    public const int DefaultStudentUserId = 1;

    public static async Task SeedDataAsync(LmsDbContext dbContext, IPasswordHasherService passwordHasher)
    {
        await SeedUsersAsync(dbContext, passwordHasher);

        var hasCourses = await dbContext.Courses.AnyAsync();
        if (hasCourses)
        {
            await SeedLessonsAsync(dbContext);
            return;
        }

        var courses = new List<Course>
        {
            new()
            {
                Code = "LMS-101",
                Title = "Introduction to LMS Workflows",
                Description = "Overview of platform structure, learner journeys, and content lifecycle in the LMS.",
                Category = "General",
                Status = CourseStatus.Published,
                LessonCount = 8,
                EnrollmentCount = 124
            },
            new()
            {
                Code = "LMS-102",
                Title = "Assessment Design Basics",
                Description = "Build quizzes and assessments with scoring rules and practical evaluation strategies.",
                Category = "Assessment",
                Status = CourseStatus.Draft,
                LessonCount = 5,
                EnrollmentCount = 0
            },
            new()
            {
                Code = "LMS-201",
                Title = "Instructor Onboarding Toolkit",
                Description = "Step-by-step training path for instructors to publish courses and track learner outcomes.",
                Category = "Instructor",
                Status = CourseStatus.Published,
                LessonCount = 11,
                EnrollmentCount = 93
            },
            new()
            {
                Code = "LMS-301",
                Title = "Legacy Curriculum Archive",
                Description = "Archived curriculum and governance notes for historical programs and audits.",
                Category = "Compliance",
                Status = CourseStatus.Archived,
                LessonCount = 15,
                EnrollmentCount = 12
            }
        };

        await dbContext.Courses.AddRangeAsync(courses);
        await dbContext.SaveChangesAsync();
        await SeedLessonsAsync(dbContext);
    }

    private static async Task SeedUsersAsync(LmsDbContext dbContext, IPasswordHasherService passwordHasher)
    {
        if (await dbContext.Users.AnyAsync()) return;

        var users = new List<User>
        {
            new User
            {
                Username = "admin@lms.com",
                Email = "admin@lms.com",
                FullName = "System Admin",
                Role = Role.Admin,
                PasswordHash = passwordHasher.HashPassword("Admin123!")
            },
            new User
            {
                Username = "instructor@lms.com",
                Email = "instructor@lms.com",
                FullName = "John Instructor",
                Role = Role.Instructor,
                PasswordHash = passwordHasher.HashPassword("Instructor123!")
            },
            new User
            {
                Username = "student@lms.com",
                Email = "student@lms.com",
                FullName = "Jane Student",
                Role = Role.Student,
                PasswordHash = passwordHasher.HashPassword("Student123!")
            }
        };

        await dbContext.Users.AddRangeAsync(users);
        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedLessonsAsync(LmsDbContext dbContext)
    {
        var hasLessons = await dbContext.Lessons.AnyAsync();
        if (hasLessons)
        {
            return;
        }

        var coursesByCode = await dbContext.Courses
            .AsNoTracking()
            .ToDictionaryAsync(x => x.Code, x => x.Id);

        var lessons = new List<Lesson>();

        if (coursesByCode.TryGetValue("LMS-101", out var c101))
        {
            lessons.AddRange(
            [
                new Lesson
                {
                    CourseId = c101,
                    Title = "Welcome and Platform Orientation",
                    Description = "Get familiar with LMS navigation, structure, and key learning workflows.",
                    OrderNumber = 1,
                    DurationMinutes = 25,
                    IsPreview = true,
                    Content = "Welcome to the Learning Management System! In this lesson, you'll explore the main navigation elements, understand how courses are structured, and learn about the key workflows that will guide your learning journey. We'll cover the dashboard, course catalog, enrollment process, and progress tracking features that make this platform effective for modern learning."
                },
                new Lesson
                {
                    CourseId = c101,
                    Title = "Building a Personal Learning Plan",
                    Description = "Create a practical plan for progressing through modules and checkpoints.",
                    OrderNumber = 2,
                    DurationMinutes = 30,
                    IsPreview = false,
                    Content = "Creating a personal learning plan is essential for success in any educational journey. This lesson will guide you through setting realistic goals, managing your time effectively, and creating milestones to track your progress. You'll learn how to balance coursework with other responsibilities and establish a routine that maximizes your learning potential."
                },
                new Lesson
                {
                    CourseId = c101,
                    Title = "Tracking Progress and Outcomes",
                    Description = "Review progress indicators and best practices for course completion.",
                    OrderNumber = 3,
                    DurationMinutes = 28,
                    IsPreview = false,
                    Content = "Understanding how to track your learning progress is crucial for achieving your educational goals. In this lesson, we'll explore the various progress indicators available in the LMS, learn how to interpret completion metrics, and discover best practices for maintaining momentum throughout your courses. You'll also learn how to use progress data to identify areas where you may need additional support or resources."
                }
            ]);
        }

        if (coursesByCode.TryGetValue("LMS-102", out var c102))
        {
            lessons.AddRange(
            [
                new Lesson
                {
                    CourseId = c102,
                    Title = "Assessment Principles",
                    Description = "Understand measurement goals and effective evaluation criteria.",
                    OrderNumber = 1,
                    DurationMinutes = 22,
                    IsPreview = true
                },
                new Lesson
                {
                    CourseId = c102,
                    Title = "Quiz Blueprinting",
                    Description = "Design balanced quiz structures that map to course objectives.",
                    OrderNumber = 2,
                    DurationMinutes = 35,
                    IsPreview = false
                },
                new Lesson
                {
                    CourseId = c102,
                    Title = "Feedback and Remediation",
                    Description = "Provide actionable learner feedback and targeted remediation paths.",
                    OrderNumber = 3,
                    DurationMinutes = 27,
                    IsPreview = false
                }
            ]);
        }

        if (coursesByCode.TryGetValue("LMS-201", out var c201))
        {
            lessons.AddRange(
            [
                new Lesson
                {
                    CourseId = c201,
                    Title = "Instructor Workspace Setup",
                    Description = "Set up instructor profile, notification settings, and teaching workspace.",
                    OrderNumber = 1,
                    DurationMinutes = 24,
                    IsPreview = true
                },
                new Lesson
                {
                    CourseId = c201,
                    Title = "Publishing Your First Course",
                    Description = "Prepare and publish a starter course using LMS content tools.",
                    OrderNumber = 2,
                    DurationMinutes = 33,
                    IsPreview = false
                },
                new Lesson
                {
                    CourseId = c201,
                    Title = "Learner Support Workflows",
                    Description = "Manage learner questions, announcements, and class follow-ups.",
                    OrderNumber = 3,
                    DurationMinutes = 26,
                    IsPreview = false
                }
            ]);
        }

        if (coursesByCode.TryGetValue("LMS-301", out var c301))
        {
            lessons.AddRange(
            [
                new Lesson
                {
                    CourseId = c301,
                    Title = "Archive Governance",
                    Description = "Understand retention policies and governance requirements for archived content.",
                    OrderNumber = 1,
                    DurationMinutes = 20,
                    IsPreview = true
                },
                new Lesson
                {
                    CourseId = c301,
                    Title = "Historical Audit Trails",
                    Description = "Navigate audit logs and maintain traceability for legacy curriculum.",
                    OrderNumber = 2,
                    DurationMinutes = 29,
                    IsPreview = false
                },
                new Lesson
                {
                    CourseId = c301,
                    Title = "Compliance Reporting",
                    Description = "Compile reports required for compliance reviews and internal controls.",
                    OrderNumber = 3,
                    DurationMinutes = 31,
                    IsPreview = false
                }
            ]);
        }

        if (lessons.Count == 0)
        {
            return;
        }

        await dbContext.Lessons.AddRangeAsync(lessons);
        await dbContext.SaveChangesAsync();
    }
}
