using System.Security.Claims;
using EventManagement.Data;
using EventManagement.DTOs.Auth;
using EventManagement.Models;
using EventManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IJwtService _jwt;

    public AuthController(ApplicationDbContext db, IJwtService jwt)
    {
        _db = db;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<ActionResult<LoginResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == email);
        if (exists)
            return BadRequest(new { message = "Email already exists" });

        var employeeRole = await _db.Roles.SingleOrDefaultAsync(r => r.Name == "Employee");
        if (employeeRole is null)
            return StatusCode(500, new { message = "Roles not seeded (Employee role missing)" });

        var user = new User
        {
            Email = email,
            FullName = request.FullName.Trim(),
            RoleId = employeeRole.Id,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            Department = request.Department?.Trim() ?? "General" //request.Department
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        // load role for token
        user.Role = employeeRole;

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return Ok(new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Role = user.Role.Name,
            ExpiresAt = expiresAt,
            Department = user.Department 
        });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Email.ToLower() == email);

        if (user is null || !user.IsActive)
            return Unauthorized(new { message = "Invalid credentials" });

        var ok = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
        if (!ok)
            return Unauthorized(new { message = "Invalid credentials" });

        var (token, expiresAt) = _jwt.GenerateToken(user);
        return Ok(new LoginResponse
        {
            Token = token,
            UserId = user.Id,
            FullName = user.FullName,
            Role = user.Role.Name,
            ExpiresAt = expiresAt,
            Department = user.Department
        });
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserProfileDto>> Me()
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized(new { message = "Invalid token" });

        var user = await _db.Users.Include(u => u.Role).SingleOrDefaultAsync(u => u.Id == userId);
        if (user is null) return Unauthorized(new { message = "User not found" });

        return Ok(new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.Name
        });
    }
    [HttpPost("dev/reset-password")]
    public async Task<IActionResult> DevResetPassword(string email, string newPassword = "Password123!")
    {
        email = email.Trim().ToLowerInvariant();

        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email.ToLower() == email);
        if (user is null) return NotFound();

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 12);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Password reset", email });
    }

}
