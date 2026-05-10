using System.Security.Claims;

namespace LMS.Api.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public int? UserId => GetUserId();
    public bool IsAuthenticated => GetUserId() != null;
    public string? UserRole => GetUserRole();

    private int? GetUserId()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
        {
            return null;
        }

        return userId;
    }

    private string? GetUserRole()
    {
        var httpContext = httpContextAccessor.HttpContext;
        if (httpContext?.User?.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var roleClaim = httpContext.User.FindFirst(ClaimTypes.Role);
        return roleClaim?.Value;
    }
}
