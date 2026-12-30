using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalSubscriptionsAPI.Contracts.Auth;
using PersonalSubscriptionsAPI.Data;
using PersonalSubscriptionsAPI.Models;
using PersonalSubscriptionsAPI.Services;

namespace PersonalSubscriptionsAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AppDbContext db,
    IJwtTokenService jwtTokenService) : ControllerBase
{
    private static readonly PasswordHasher<AppUser> PasswordHasher = new();

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var exists = await db.Users.AsNoTracking()
            .AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (exists)
        {
            return Conflict(new { title = "Email already registered" });
        }

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = string.Empty,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        user.PasswordHash = PasswordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        var token = jwtTokenService.CreateAccessToken(user);
        return Ok(new AuthResponse(token.AccessToken, token.ExpiresAt));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return Unauthorized();
        }

        var verify = PasswordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verify == PasswordVerificationResult.Failed)
        {
            return Unauthorized();
        }

        var token = jwtTokenService.CreateAccessToken(user);
        return Ok(new AuthResponse(token.AccessToken, token.ExpiresAt));
    }
}