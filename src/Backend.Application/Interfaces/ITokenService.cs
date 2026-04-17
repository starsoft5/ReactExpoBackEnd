using Backend.Domain.Entities;

namespace Backend.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    int? ValidateTokenAndGetUserId(string token);
}
