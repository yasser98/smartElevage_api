using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using smartElevage_api.Data;
using smartElevage_api.DTOs.Auth;
using smartElevage_api.Entities;
using smartElevage_api.Services;

namespace smartElevage_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtService jwt) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (await db.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict(new { message = "Email already in use." });

        if (dto.Role != "farmer" && dto.Role != "buyer")
            return BadRequest(new { message = "Role must be 'farmer' or 'buyer'." });

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = dto.Email.ToLower().Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            FullName = dto.FullName,
            Phone = dto.Phone,
            City = dto.City,
            IsVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Ok(new AuthResponseDto(
            jwt.GenerateToken(user),
            user.Role,
            user.FullName,
            user.Id));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await db.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower().Trim());

        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(new AuthResponseDto(
            jwt.GenerateToken(user),
            user.Role,
            user.FullName,
            user.Id));
    }
}