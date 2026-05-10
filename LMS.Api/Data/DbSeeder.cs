using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Data;

public static class DbSeeder
{
    public const int DefaultStudentUserId = 1;

    public static async Task SeedCoursesAsync(LmsDbContext dbContext)
    {
        await EnsureUsersTableAsync(dbContext);
        await EnsureEnrollmentsTableAsync(dbContext);
        await EnsureLessonsTableAsync(dbContext);
        await EnsureCourseDescriptionColumnAsync(dbContext);
        await SeedDefaultUserAsync(dbContext);

        var hasCourses = await dbContext.Courses.AnyAsync();
        if (hasCourses)
        {
            await SeedMissingCourseDescriptionsAsync(dbContext);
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

    private static async Task EnsureUsersTableAsync(LmsDbContext dbContext)
    {
        const string sql = """
            IF OBJECT_ID('Users', 'U') IS NULL
            BEGIN
                CREATE TABLE [Users]
                (
                    [Id] INT NOT NULL PRIMARY KEY,
                    [Username] NVARCHAR(100) NOT NULL
                )
            END
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task EnsureEnrollmentsTableAsync(LmsDbContext dbContext)
    {
        const string sql = """
            IF OBJECT_ID('Enrollments', 'U') IS NULL
            BEGIN
                CREATE TABLE [Enrollments]
                (
                    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CourseId] INT NOT NULL,
                    [UserId] INT NOT NULL,
                    [EnrolledAt] DATETIME2 NOT NULL,
                    CONSTRAINT [FK_Enrollments_Courses_CourseId]
                        FOREIGN KEY ([CourseId]) REFERENCES [Courses]([Id]) ON DELETE CASCADE,
                    CONSTRAINT [FK_Enrollments_Users_UserId]
                        FOREIGN KEY ([UserId]) REFERENCES [Users]([Id]) ON DELETE CASCADE
                )
            END

            IF NOT EXISTS (
                SELECT 1 FROM sys.indexes
                WHERE name = 'IX_Enrollments_CourseId_UserId'
                    AND object_id = OBJECT_ID('Enrollments')
            )
            BEGIN
                CREATE UNIQUE INDEX [IX_Enrollments_CourseId_UserId]
                ON [Enrollments]([CourseId], [UserId])
            END
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task EnsureCourseDescriptionColumnAsync(LmsDbContext dbContext)
    {
        const string sql = """
            IF COL_LENGTH('Courses', 'Description') IS NULL
            BEGIN
                ALTER TABLE Courses
                ADD Description NVARCHAR(2000) NOT NULL
                    CONSTRAINT DF_Courses_Description DEFAULT('')
            END
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task SeedMissingCourseDescriptionsAsync(LmsDbContext dbContext)
    {
        const string sql = """
            UPDATE Courses
            SET Description = CASE Code
                WHEN 'LMS-101' THEN 'Overview of platform structure, learner journeys, and content lifecycle in the LMS.'
                WHEN 'LMS-102' THEN 'Build quizzes and assessments with scoring rules and practical evaluation strategies.'
                WHEN 'LMS-201' THEN 'Step-by-step training path for instructors to publish courses and track learner outcomes.'
                WHEN 'LMS-301' THEN 'Archived curriculum and governance notes for historical programs and audits.'
                ELSE Description
            END
            WHERE ISNULL(Description, '') = ''
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task SeedDefaultUserAsync(LmsDbContext dbContext)
    {
        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [Id] = 1)
            BEGIN
                DECLARE @isIdentity INT = COLUMNPROPERTY(OBJECT_ID('Users'), 'Id', 'IsIdentity');

                IF @isIdentity = 1
                BEGIN
                    SET IDENTITY_INSERT [Users] ON;
                    INSERT INTO [Users] ([Id], [Username]) VALUES (1, 'student.demo');
                    SET IDENTITY_INSERT [Users] OFF;
                END
                ELSE
                BEGIN
                    INSERT INTO [Users] ([Id], [Username]) VALUES (1, 'student.demo');
                END
            END
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
    }

    private static async Task EnsureLessonsTableAsync(LmsDbContext dbContext)
    {
        const string sql = """
            IF OBJECT_ID('Lessons', 'U') IS NULL
            BEGIN
                CREATE TABLE [Lessons]
                (
                    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    [CourseId] INT NOT NULL,
                    [Title] NVARCHAR(200) NOT NULL,
                    [Description] NVARCHAR(2000) NOT NULL,
                    [OrderNumber] INT NOT NULL,
                    [DurationMinutes] INT NOT NULL,
                    [IsPreview] BIT NOT NULL,
                    CONSTRAINT [FK_Lessons_Courses_CourseId]
                        FOREIGN KEY ([CourseId]) REFERENCES [Courses]([Id]) ON DELETE CASCADE
                )
            END

            IF NOT EXISTS (
                SELECT 1 FROM sys.indexes
                WHERE name = 'IX_Lessons_CourseId_OrderNumber'
                    AND object_id = OBJECT_ID('Lessons')
            )
            BEGIN
                CREATE UNIQUE INDEX [IX_Lessons_CourseId_OrderNumber]
                ON [Lessons]([CourseId], [OrderNumber])
            END
            """;

        await dbContext.Database.ExecuteSqlRawAsync(sql);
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
                    IsPreview = true
                },
                new Lesson
                {
                    CourseId = c101,
                    Title = "Building a Personal Learning Plan",
                    Description = "Create a practical plan for progressing through modules and checkpoints.",
                    OrderNumber = 2,
                    DurationMinutes = 30,
                    IsPreview = false
                },
                new Lesson
                {
                    CourseId = c101,
                    Title = "Tracking Progress and Outcomes",
                    Description = "Review progress indicators and best practices for course completion.",
                    OrderNumber = 3,
                    DurationMinutes = 28,
                    IsPreview = false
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
