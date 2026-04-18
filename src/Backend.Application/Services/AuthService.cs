using System.Security.Cryptography;
using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Domain.Entities;
using Backend.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Backend.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        ITokenService tokenService,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _emailService = emailService;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _userRepository.GetByEmailAsync(loginDto.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        user.LastLoginAt = DateTime.UtcNow;
        var refreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.UpdateAsync(user);

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateAccessToken(user),
            RefreshToken = refreshToken,
            User = MapToDto(user),
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        if (await _userRepository.EmailExistsAsync(registerDto.Email))
            throw new InvalidOperationException("A user with this email already exists.");

        var user = new User
        {
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Email = registerDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
            Role = "User",
            IsActive = true,
        };

        var created = await _userRepository.AddAsync(user);

        var refreshToken = _tokenService.GenerateRefreshToken();
        created.RefreshToken = refreshToken;
        created.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.UpdateAsync(created);

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateAccessToken(created),
            RefreshToken = refreshToken,
            User = MapToDto(created),
        };
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto tokenRequest)
    {
        var userId = _tokenService.ValidateTokenAndGetUserId(tokenRequest.Token);
        if (userId == null)
            throw new UnauthorizedAccessException("Invalid token.");

        var user = await _userRepository.GetByIdAsync(userId.Value)
            ?? throw new UnauthorizedAccessException("User not found.");

        if (user.RefreshToken != tokenRequest.RefreshToken ||
            user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var newRefreshToken = _tokenService.GenerateRefreshToken();
        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.UpdateAsync(user);

        return new AuthResponseDto
        {
            Token = _tokenService.GenerateAccessToken(user),
            RefreshToken = newRefreshToken,
            User = MapToDto(user),
        };
    }

    public async Task LogoutAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return;

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userRepository.UpdateAsync(user);
    }

    public async Task<ForgotPasswordResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        const string genericMessage =
            "If an account with that email exists, a password reset link has been sent.";

        var user = await _userRepository.GetByEmailAsync(dto.Email);
        if (user == null || !user.IsActive)
            return new ForgotPasswordResponseDto { Message = genericMessage };

        var token = GenerateResetToken();
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddHours(1);
        await _userRepository.UpdateAsync(user);

        var frontendUrl = _configuration["App:FrontendUrl"] ?? "http://localhost:3000";
        var resetLink =
            $"{frontendUrl.TrimEnd('/')}/reset-password" +
            $"?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(token)}";

        await _emailService.SendPasswordResetEmailAsync(
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim(),
            resetLink);

        return new ForgotPasswordResponseDto { Message = genericMessage };
    }

    public async Task<ResetPasswordResponseDto> ResetPasswordAsync(ResetPasswordDto dto)
    {
        // DEBUG: temporary distinct messages to diagnose which guard fails. Revert to
        // the single generic "Invalid or expired reset link." message before production.
        if (string.IsNullOrWhiteSpace(dto.Token))
            throw new UnauthorizedAccessException($"debug: empty token (email=[{dto.Email}])");

        var user = await _userRepository.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException($"debug: no user for email=[{dto.Email}]");

        if (user.PasswordResetToken == null)
            throw new UnauthorizedAccessException("debug: user has no stored reset token");
        if (user.PasswordResetToken != dto.Token)
            throw new UnauthorizedAccessException(
                $"debug: token mismatch stored=[{user.PasswordResetToken}] (len={user.PasswordResetToken.Length}) body=[{dto.Token}] (len={dto.Token.Length})");
        if (user.PasswordResetTokenExpiry == null)
            throw new UnauthorizedAccessException("debug: expiry is null");
        if (user.PasswordResetTokenExpiry <= DateTime.UtcNow)
            throw new UnauthorizedAccessException(
                $"debug: expired at {user.PasswordResetTokenExpiry:O} (now {DateTime.UtcNow:O})");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = null;
        await _userRepository.UpdateAsync(user);

        return new ResetPasswordResponseDto
        {
            Message = "Password has been reset. You can now sign in with your new password.",
        };
    }

    private static string GenerateResetToken()
    {
        var bytes = RandomNumberGenerator.GetBytes(32);
        return Convert.ToBase64String(bytes)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    public OidcConfigurationDto GetOidcConfiguration()
    {
        return new OidcConfigurationDto
        {
            Authority = _configuration["Jwt:Issuer"] ?? "https://localhost:7001",
            ClientId = _configuration["OAuth:ClientId"] ?? "nextjs-app",
            RedirectUri = _configuration["OAuth:RedirectUri"] ?? "http://localhost:3000/auth/callback",
            PostLogoutRedirectUri = _configuration["OAuth:PostLogoutRedirectUri"] ?? "http://localhost:3000",
            ResponseType = "code",
            Scope = "openid profile email",
        };
    }

    private static UserDto MapToDto(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Phone = user.Phone,
        Address = user.Address,
        City = user.City,
        State = user.State,
        ZipCode = user.ZipCode,
        Country = user.Country,
        DateOfBirth = user.DateOfBirth,
        Role = user.Role,
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
    };
}
