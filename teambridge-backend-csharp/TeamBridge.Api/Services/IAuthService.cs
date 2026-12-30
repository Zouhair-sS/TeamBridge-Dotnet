using TeamBridge.Api.DTOs.Auth;

namespace TeamBridge.Api.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<LoginResponse> RefreshTokenAsync(string? refreshToken);
}
