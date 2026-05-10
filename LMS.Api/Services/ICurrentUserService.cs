namespace LMS.Api.Services;

public interface ICurrentUserService
{
    int? UserId { get; }
    bool IsAuthenticated { get; }
    string? UserRole { get; }
}
