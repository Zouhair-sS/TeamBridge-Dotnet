using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class CompetenceRequiseDTO
{
    public long Id { get; set; }
    public long TacheId { get; set; }
    public long CompetenceId { get; set; }
    public string CompetenceNom { get; set; } = string.Empty;
    public string? CompetenceCategorie { get; set; }
    public NiveauCompetence NiveauMinimum { get; set; }
    public int? Priorite { get; set; }
}
