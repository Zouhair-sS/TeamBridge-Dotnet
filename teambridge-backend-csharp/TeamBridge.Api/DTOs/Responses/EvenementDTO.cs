using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class EvenementDTO
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public TypeEvenement Type { get; set; }
    public DateTime DateDebut { get; set; }
    public DateTime? DateFin { get; set; }
    public string? Lieu { get; set; }
    public string? Description { get; set; }
    public int? CapaciteMax { get; set; }
    public long? ProjetId { get; set; }
    public string? ProjetNom { get; set; }
    public int NbParticipants { get; set; }
    public List<UserResumeDTO> ParticipantsRecents { get; set; } = [];
    public bool EstComplet { get; set; }
    public bool EstPasse { get; set; }
}
