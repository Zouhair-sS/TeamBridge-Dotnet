using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class UserDTO
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    public string? PhotoUrl { get; set; }
    public Role Role { get; set; }
    public string? Poste { get; set; }
    public string? Bio { get; set; }
    public DateTime DateInscription { get; set; }
    public DateTime? DerniereConnexion { get; set; }
}
