using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class UserResumeDTO
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public Role Role { get; set; }
    public string? Poste { get; set; }
}
