using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Type { get; set; } = "Bearer";
    public long UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public Role Role { get; set; }
    public string? PhotoUrl { get; set; }
}
