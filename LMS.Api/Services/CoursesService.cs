using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class CoursesService(LmsDbContext dbContext, ICurrentUserService currentUserService, ICertificateService certificateService, INotificationService notificationService) : ICoursesService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly ICurrentUserService _currentUserService = currentUserService;
    private readonly ICertificateService _certificateService = certificateService;
    private readonly INotificationService _notificationService = notificationService;

    public async Task<ApiResult<List<LessonDto>>> GetLessonsByCourseIdAsync(int courseId)
    {
        var courseExists = await _dbContext.Courses.AsNoTracking().AnyAsync(x => x.Id == courseId);
        if (!courseExists)
        {
            return ApiResult<List<LessonDto>>.Fail("Course not found");
        }

        var lessons = await _dbContext.Lessons
            .AsNoTracking()
            .Where(x => x.CourseId == courseId)
            .OrderBy(x => x.OrderNumber)
            .Select(x => new LessonDto
            {
                Id = x.Id.ToString(),
                CourseId = x.CourseId.ToString(),
                Title = x.Title,
                Description = x.Description,
                OrderNumber = x.OrderNumber,
                DurationMinutes = x.DurationMinutes,
                IsPreview = x.IsPreview
            })
            .ToListAsync();

        return ApiResult<List<LessonDto>>.Ok(lessons);
    }

    public async Task<ApiResult<LessonDetailDto>> GetLessonByIdAsync(int courseId, int lessonId)
    {
        var courseExists = await _dbContext.Courses.AsNoTracking().AnyAsync(x => x.Id == courseId);
        if (!courseExists)
        {
            return ApiResult<LessonDetailDto>.Fail("Course not found");
        }

        var lesson = await _dbContext.Lessons
            .AsNoTracking()
            .Where(x => x.CourseId == courseId && x.Id == lessonId)
            .Select(x => new LessonDetailDto
            {
                Id = x.Id.ToString(),
                CourseId = x.CourseId.ToString(),
                Title = x.Title,
                Description = x.Description,
                OrderNumber = x.OrderNumber,
                DurationMinutes = x.DurationMinutes,
                IsPreview = x.IsPreview,
                Content = x.Content
            })
            .FirstOrDefaultAsync();

        if (lesson is null)
        {
            return ApiResult<LessonDetailDto>.Fail("Lesson not found");
        }

        return ApiResult<LessonDetailDto>.Ok(lesson);
    }

    public async Task<ApiResult<string>> CompleteLessonAsync(int courseId, int lessonId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<string>.Fail("User is not authenticated");
        }

        // Validate course exists
        var courseExists = await _dbContext.Courses.AsNoTracking().AnyAsync(x => x.Id == courseId);
        if (!courseExists)
        {
            return ApiResult<string>.Fail("Course not found");
        }

        // Validate lesson exists under course
        var lessonExists = await _dbContext.Lessons.AsNoTracking().AnyAsync(x => x.Id == lessonId && x.CourseId == courseId);
        if (!lessonExists)
        {
            return ApiResult<string>.Fail("Lesson not found");
        }

        // Validate user is enrolled in course
        var isEnrolled = await _dbContext.Enrollments
            .AnyAsync(x => x.CourseId == courseId && x.UserId == _currentUserService.UserId);
        if (!isEnrolled)
        {
            return ApiResult<string>.Fail("You must enroll before completing lessons");
        }

        // Check if lesson already completed
        var alreadyCompleted = await _dbContext.LessonProgress
            .AnyAsync(x => x.CourseId == courseId && x.LessonId == lessonId && x.UserId == _currentUserService.UserId);
        if (alreadyCompleted)
        {
            return ApiResult<string>.Fail("Lesson already completed");
        }

        // Create lesson progress record
        var lessonProgress = new LessonProgress
        {
            UserId = _currentUserService.UserId.Value,
            CourseId = courseId,
            LessonId = lessonId,
            CompletedAt = DateTime.UtcNow
        };

        _dbContext.LessonProgress.Add(lessonProgress);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResult<string>.Fail("Lesson already completed");
        }

        // Send lesson completion notification and check if course is completed
        _ = Task.Run(async () =>
        {
            try
            {
                // Get lesson details for notification
                var lesson = await _dbContext.Lessons
                    .Include(x => x.Course)
                    .FirstOrDefaultAsync(x => x.Id == lessonId && x.CourseId == courseId);

                if (lesson != null && lesson.Course != null)
                {
                    await _notificationService.SendLessonCompletedNotification(_currentUserService.UserId!.Value, lesson.Title, lesson.Course.Title);
                }

                // Check if course is completed and generate certificate if needed
                await _certificateService.CheckAndGenerateCertificateAsync(_currentUserService.UserId!.Value, courseId);
            }
            catch
            {
                // Log error but don't fail the lesson completion
                // Certificate generation can be retried later
            }
        });

        return ApiResult<string>.Ok("Lesson completed");
    }

    public async Task<ApiResult<List<MyCourseDto>>> GetMyCoursesAsync()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<List<MyCourseDto>>.Fail("User is not authenticated");
        }

        var courses = await (
            from enrollment in _dbContext.Enrollments.AsNoTracking()
            join course in _dbContext.Courses.AsNoTracking()
                on enrollment.CourseId equals course.Id
            where enrollment.UserId == _currentUserService.UserId
            orderby course.Title
            select new { course, enrollment }
            )
            .ToListAsync();

        var courseIds = courses.Select(x => x.course.Id).ToList();
        var lessonCounts = await _dbContext.Lessons
            .AsNoTracking()
            .Where(x => courseIds.Contains(x.CourseId))
            .GroupBy(x => x.CourseId)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        var completedLessonCounts = await _dbContext.LessonProgress
            .AsNoTracking()
            .Where(x => courseIds.Contains(x.CourseId) && x.UserId == _currentUserService.UserId)
            .GroupBy(x => x.CourseId)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        var myCourses = courses.Select(x =>
        {
            var totalLessons = lessonCounts.GetValueOrDefault(x.course.Id, 0);
            var completedLessons = completedLessonCounts.GetValueOrDefault(x.course.Id, 0);
            var progressPercentage = totalLessons > 0 ? (int)Math.Round((double)completedLessons / totalLessons * 100) : 0;

            return new MyCourseDto
            {
                Id = x.course.Id.ToString(),
                Code = x.course.Code,
                Title = x.course.Title,
                Category = x.course.Category,
                Status = x.course.Status.ToString(),
                LessonCount = x.course.LessonCount,
                EnrollmentCount = x.course.EnrollmentCount,
                CompletedLessons = completedLessons,
                TotalLessons = totalLessons,
                ProgressPercentage = progressPercentage
            };
        }).ToList();

        return ApiResult<List<MyCourseDto>>.Ok(myCourses);
    }

    public async Task<ApiResult<CourseDetailDto>> CreateCourseAsync(CreateCourseRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<CourseDetailDto>.Fail("User is not authenticated");
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return ApiResult<CourseDetailDto>.Fail("Course code is required");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ApiResult<CourseDetailDto>.Fail("Course title is required");
        }

        // Check for duplicate course code
        var existingCourse = await _dbContext.Courses
            .AnyAsync(x => x.Code == request.Code);

        if (existingCourse)
        {
            return ApiResult<CourseDetailDto>.Fail("Course code already exists");
        }

        // Parse status string to enum
        if (!Enum.TryParse<CourseStatus>(request.Status, out var courseStatus))
        {
            courseStatus = CourseStatus.Draft; // Default to Draft
        }

        // Create new course
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Status = courseStatus,
            LessonCount = request.LessonCount,
            EnrollmentCount = 0,
            CreatedByUserId = _currentUserService.UserId!.Value
        };

        _dbContext.Courses.Add(course);

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResult<CourseDetailDto>.Fail("Failed to create course");
        }

        var courseDetail = new CourseDetailDto
        {
            Id = course.Id.ToString(),
            Code = course.Code,
            Title = course.Title,
            Description = course.Description,
            Category = course.Category,
            Status = course.Status.ToString(),
            LessonCount = course.LessonCount,
            EnrollmentCount = course.EnrollmentCount
        };

        return ApiResult<CourseDetailDto>.Ok(courseDetail);
    }

    public async Task<ApiResult<LessonDetailDto>> CreateLessonAsync(int courseId, CreateLessonRequestDto request)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<LessonDetailDto>.Fail("User is not authenticated");
        }

        // Validate course exists
        var course = await _dbContext.Courses.FirstOrDefaultAsync(x => x.Id == courseId);
        if (course == null)
        {
            return ApiResult<LessonDetailDto>.Fail("Course not found");
        }

        // Validate required fields
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return ApiResult<LessonDetailDto>.Fail("Lesson title is required");
        }

        if (request.OrderNumber <= 0)
        {
            return ApiResult<LessonDetailDto>.Fail("Order number must be positive");
        }

        // Check for duplicate order number in the same course
        var existingLesson = await _dbContext.Lessons
            .AnyAsync(x => x.CourseId == courseId && x.OrderNumber == request.OrderNumber);

        if (existingLesson)
        {
            return ApiResult<LessonDetailDto>.Fail("A lesson with this order number already exists in this course");
        }

        // Create new lesson
        var lesson = new Lesson
        {
            CourseId = courseId,
            Title = request.Title,
            Description = request.Description,
            OrderNumber = request.OrderNumber,
            DurationMinutes = request.DurationMinutes,
            IsPreview = request.IsPreview,
            Content = request.Content
        };

        _dbContext.Lessons.Add(lesson);

        // Update course lesson count
        course.LessonCount += 1;

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResult<LessonDetailDto>.Fail("Failed to create lesson");
        }

        var lessonDetail = new LessonDetailDto
        {
            Id = lesson.Id.ToString(),
            CourseId = lesson.CourseId.ToString(),
            Title = lesson.Title,
            Description = lesson.Description,
            OrderNumber = lesson.OrderNumber,
            DurationMinutes = lesson.DurationMinutes,
            IsPreview = lesson.IsPreview,
            Content = lesson.Content
        };

        return ApiResult<LessonDetailDto>.Ok(lessonDetail);
    }

    public async Task<ApiResult<string>> EnrollAsync(int courseId)
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<string>.Fail("User is not authenticated");
        }

        var course = await _dbContext.Courses.FirstOrDefaultAsync(x => x.Id == courseId);
        if (course is null)
        {
            return ApiResult<string>.Fail("Course not found");
        }

        var isAlreadyEnrolled = await _dbContext.Enrollments
            .AnyAsync(x => x.CourseId == courseId && x.UserId == _currentUserService.UserId);

        if (isAlreadyEnrolled)
        {
            return ApiResult<string>.Fail("Already enrolled in this course");
        }

        var enrollment = new Enrollment
        {
            CourseId = courseId,
            UserId = _currentUserService.UserId.Value,
            EnrolledAt = DateTime.UtcNow
        };

        _dbContext.Enrollments.Add(enrollment);
        course.EnrollmentCount += 1;

        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResult<string>.Fail("Already enrolled in this course");
        }

        // Send enrollment notification
        _ = Task.Run(async () =>
        {
            try
            {
                await _notificationService.SendEnrollmentSuccessNotification(_currentUserService.UserId!.Value, course.Title);
            }
            catch
            {
                // Log error but don't fail the enrollment
            }
        });

        return ApiResult<string>.Ok("Enrollment successful", "Enrollment successful");
    }

    public async Task<ApiResult<CourseDetailDto>> GetCourseByIdAsync(int id)
    {
        var course = await _dbContext.Courses
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new CourseDetailDto
            {
                Id = x.Id.ToString(),
                Code = x.Code,
                Title = x.Title,
                Description = x.Description,
                Category = x.Category,
                Status = x.Status.ToString(),
                LessonCount = x.LessonCount,
                EnrollmentCount = x.EnrollmentCount
            })
            .FirstOrDefaultAsync();

        if (course is null)
        {
            return ApiResult<CourseDetailDto>.Fail("Course not found");
        }

        return ApiResult<CourseDetailDto>.Ok(course);
    }

    public async Task<ApiResult<PagedResult<CourseDto>>> GetCoursesAsync(CourseQuery query)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        IQueryable<Course> coursesQuery = _dbContext.Courses.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var searchTerm = query.Search.Trim();
            coursesQuery = coursesQuery.Where(x => EF.Functions.Like(x.Title, $"%{searchTerm}%"));
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var statusValue = query.Status.Trim();
            var parsedStatus = Enum.TryParse<CourseStatus>(statusValue, true, out var courseStatus);
            if (!parsedStatus)
            {
                return ApiResult<PagedResult<CourseDto>>.Fail(
                    "Invalid status filter. Allowed values: Draft, Published, Archived.");
            }

            coursesQuery = coursesQuery.Where(x => x.Status == courseStatus);
        }

        var totalCount = await coursesQuery.CountAsync();

        var items = await coursesQuery
            .OrderBy(x => x.Title)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CourseDto
            {
                Id = x.Id.ToString(),
                Code = x.Code,
                Title = x.Title,
                Category = x.Category,
                Status = x.Status.ToString(),
                LessonCount = x.LessonCount,
                EnrollmentCount = x.EnrollmentCount
            })
            .ToListAsync();

        var pagedResult = new PagedResult<CourseDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return ApiResult<PagedResult<CourseDto>>.Ok(pagedResult);
    }

    public async Task<ApiResult<List<CourseDto>>> GetInstructorCoursesAsync()
    {
        if (!_currentUserService.IsAuthenticated || _currentUserService.UserId == null)
        {
            return ApiResult<List<CourseDto>>.Fail("User is not authenticated");
        }

        var userRole = _currentUserService.UserRole;
        if (userRole != Role.Instructor && userRole != Role.Admin)
        {
            return ApiResult<List<CourseDto>>.Fail("Access denied");
        }

        var courses = await _dbContext.Courses
            .Where(x => userRole == Role.Admin || x.CreatedByUserId == _currentUserService.UserId.Value)
            .Select(x => new CourseDto
            {
                Id = x.Id.ToString(),
                Code = x.Code,
                Title = x.Title,
                Status = x.Status.ToString(),
                LessonCount = x.LessonCount,
                EnrollmentCount = x.EnrollmentCount
            })
            .OrderBy(x => x.Title)
            .ToListAsync();

        return ApiResult<List<CourseDto>>.Ok(courses);
    }
}
