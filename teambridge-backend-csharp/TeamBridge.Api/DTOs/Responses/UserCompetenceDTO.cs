using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class UserCompetenceDTO
{
    public long Id { get; set; }
    public long CompetenceId { get; set; }
    public string CompetenceNom { get; set; } = string.Empty;
    public string? CompetenceCategorie { get; set; }
    public NiveauCompetence Niveau { get; set; }
    public int? AnneesExperience { get; set; }
    public string? Commentaire { get; set; }
    public string NiveauLibelle { get; set; } = string.Empty;
}
