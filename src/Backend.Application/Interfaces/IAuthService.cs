using Backend.Application.DTOs;

namespace Backend.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResponseDto> RefreshTokenAsync(TokenRequestDto tokenRequest);
    Task LogoutAsync(int userId);
    Task<ForgotPasswordResponseDto> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<ResetPasswordResponseDto> ResetPasswordAsync(ResetPasswordDto dto);
    OidcConfigurationDto GetOidcConfiguration();
}
