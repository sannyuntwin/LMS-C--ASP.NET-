namespace LMS.Api.Services;

public interface IJwtTokenService
{
    string GenerateToken(int userId, string email, string role);
}
