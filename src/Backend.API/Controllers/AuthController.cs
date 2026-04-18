using System.Security.Claims;
using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Login with email and password. Returns JWT access token + refresh token.
    /// OAuth 2.0 Resource Owner Password flow.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var result = await _authService.LoginAsync(loginDto);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Register a new user account.
    /// </summary>
    [AllowAnonymous]
    //[Authorize(Roles = "Admin,User")]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var result = await _authService.RegisterAsync(registerDto);
            return CreatedAtAction(nameof(Register), result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Refresh an expired access token using a valid refresh token.
    /// OAuth 2.0 Token Refresh flow.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] TokenRequestDto tokenRequest)
    {
        try
        {
            var result = await _authService.RefreshTokenAsync(tokenRequest);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Logout the current user. Invalidates the refresh token.
    /// </summary>
    [Authorize(Roles = "Admin,User")]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
            return Unauthorized(new { message = "Invalid token." });

        await _authService.LogoutAsync(userId);
        return Ok(new { message = "Logged out successfully." });
    }

    /// <summary>
    /// Request a password reset. Emails a reset link to the user if the
    /// account exists. Always returns a generic success message to avoid
    /// leaking which emails are registered.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var result = await _authService.ForgotPasswordAsync(dto);
        return Ok(result);
    }

    /// <summary>
    /// Complete a password reset using the token emailed to the user.
    /// Validates the token + expiry and updates PasswordHash.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword()
    {
        // DEBUG: read raw body and log verbatim before model binding, so we see
        // exactly what the client sent. Revert to [FromBody] ResetPasswordDto dto
        // once the token-missing issue is identified.
        Request.EnableBuffering();
        Request.Body.Position = 0;
        using var reader = new System.IO.StreamReader(
            Request.Body, System.Text.Encoding.UTF8, leaveOpen: true);
        var rawBody = await reader.ReadToEndAsync();
        Request.Body.Position = 0;
        Console.WriteLine($"[ResetPassword] Content-Type={Request.ContentType}");
        Console.WriteLine($"[ResetPassword] Raw body=[{rawBody}]");

        ResetPasswordDto? dto;
        try
        {
            dto = System.Text.Json.JsonSerializer.Deserialize<ResetPasswordDto>(
                rawBody,
                new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }
        catch (System.Text.Json.JsonException ex)
        {
            return BadRequest(new { message = $"debug: invalid JSON — {ex.Message}" });
        }
        if (dto == null)
            return BadRequest(new { message = "debug: dto was null after deserialization" });

        Console.WriteLine($"[ResetPassword] Parsed Email=[{dto.Email}] Token=[{dto.Token}] (tokenLen={dto.Token?.Length ?? -1})");

        try
        {
            var result = await _authService.ResetPasswordAsync(dto);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Returns OIDC discovery configuration for the frontend client.
    /// </summary>
    [AllowAnonymous]
    [HttpGet(".well-known/openid-configuration")]
    public IActionResult GetOidcConfiguration()
    {
        var config = _authService.GetOidcConfiguration();
        return Ok(config);
    }
}
