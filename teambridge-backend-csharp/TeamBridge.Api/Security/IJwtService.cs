namespace TeamBridge.Api.Security;

public interface IJwtService
{
    string GenerateToken(string email, long userId, string role);
    string GenerateRefreshToken(string email, long userId);
    Task<long?> ValidateRefreshTokenAsync(string? refreshToken);
}
