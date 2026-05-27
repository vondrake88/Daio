using System.Security.Claims;
using DaioApi.Data;
using DaioApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DaioApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext db, TokenService tokenService)
    {
        _db = db;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        if (user.IsBanned)
            return Unauthorized(new { message = "Your account has been banned." });

        var expiresAt = _tokenService.ExpiresAt;
        var token = _tokenService.Generate(user);

        return Ok(new AuthResponse(
            token,
            expiresAt,
            new UserProfileDto(user.Id, user.Name, user.Email, user.Role.ToString())));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var exists = await _db.Users
            .AnyAsync(u => u.Email.ToLower() == request.Email.ToLower());

        if (exists)
            return Conflict(new { message = "Email is already registered." });

        var now = DateTime.UtcNow;
        var user = new UserEntity
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Phone = request.Phone,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 12),
            Role = UserRole.Customer,
            IsBanned = false,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var expiresAt = _tokenService.ExpiresAt;
        var token = _tokenService.Generate(user);

        return Ok(new AuthResponse(
            token,
            expiresAt,
            new UserProfileDto(user.Id, user.Name, user.Email, user.Role.ToString())));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users.FindAsync(userId);

        if (user is null)
            return NotFound(new { message = "User not found." });

        return Ok(new UserProfileDto(user.Id, user.Name, user.Email, user.Role.ToString()));
    }
}
