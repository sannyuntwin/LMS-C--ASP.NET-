using LMS.Api.Data;
using LMS.Api.Dtos;
using LMS.Api.Dtos.Auth;
using LMS.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LMS.Api.Services;

public class AuthService(
    LmsDbContext dbContext,
    IPasswordHasherService passwordHasher,
    IJwtTokenService jwtTokenService,
    INotificationService notificationService) : IAuthService
{
    private readonly LmsDbContext _dbContext = dbContext;
    private readonly IPasswordHasherService _passwordHasher = passwordHasher;
    private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
    private readonly INotificationService _notificationService = notificationService;

    public async Task<ApiResult<string>> RegisterAsync(RegisterRequestDto request)
    {
        // Validate role
        if (!IsValidRole(request.Role))
        {
            return ApiResult<string>.Fail("Invalid role. Valid roles: Student, Instructor, Admin");
        }

        // Check if email already exists
        var existingUser = await dbContext.Users
            .AnyAsync(u => u.Email == request.Email);

        if (existingUser)
        {
            return ApiResult<string>.Fail("Email already registered");
        }

        // Create new user
        var user = new User
        {
            Username = request.Email, // Use email as username for simplicity
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = passwordHasher.HashPassword(request.Password),
            Role = request.Role
        };

        dbContext.Users.Add(user);

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return ApiResult<string>.Fail("Registration failed. Please try again.");
        }

        // Send welcome notification
        _ = Task.Run(async () =>
        {
            try
            {
                await _notificationService.SendWelcomeNotification(user.Id, user.FullName);
            }
            catch
            {
                // Log error but don't fail the registration
            }
        });

        return ApiResult<string>.Ok("Registration successful");
    }

    public async Task<ApiResult<LoginResponseDto>> LoginAsync(LoginRequestDto request)
    {
        // Find user by email
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null)
        {
            return ApiResult<LoginResponseDto>.Fail("Invalid email or password");
        }

        // Verify password
        if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            return ApiResult<LoginResponseDto>.Fail("Invalid email or password");
        }

        // Generate JWT token
        var token = jwtTokenService.GenerateToken(user.Id, user.Email, user.Role);

        var response = new LoginResponseDto
        {
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };

        return ApiResult<LoginResponseDto>.Ok(response);
    }

    private static bool IsValidRole(string role)
    {
        return role == Role.Student || role == Role.Instructor || role == Role.Admin;
    }
}
