using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class CoursesService(LmsDbContext dbContext) : ICoursesService
{
    private const int TemporaryStudentUserId = DbSeeder.DefaultStudentUserId;
    private readonly LmsDbContext _dbContext = dbContext;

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

    public async Task<ApiResult<List<CourseDto>>> GetMyCoursesAsync()
    {
        var courses = await (
            from enrollment in _dbContext.Enrollments.AsNoTracking()
            join course in _dbContext.Courses.AsNoTracking()
                on enrollment.CourseId equals course.Id
            where enrollment.UserId == TemporaryStudentUserId
            orderby course.Title
            select new CourseDto
            {
                Id = course.Id.ToString(),
                Code = course.Code,
                Title = course.Title,
                Category = course.Category,
                Status = course.Status.ToString(),
                LessonCount = course.LessonCount,
                EnrollmentCount = course.EnrollmentCount
            })
            .ToListAsync();

        return ApiResult<List<CourseDto>>.Ok(courses);
    }

    public async Task<ApiResult<string>> EnrollAsync(int courseId)
    {
        var course = await _dbContext.Courses.FirstOrDefaultAsync(x => x.Id == courseId);
        if (course is null)
        {
            return ApiResult<string>.Fail("Course not found");
        }

        var isAlreadyEnrolled = await _dbContext.Enrollments
            .AnyAsync(x => x.CourseId == courseId && x.UserId == TemporaryStudentUserId);

        if (isAlreadyEnrolled)
        {
            return ApiResult<string>.Fail("Already enrolled in this course");
        }

        var enrollment = new Enrollment
        {
            CourseId = courseId,
            UserId = TemporaryStudentUserId,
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
}
