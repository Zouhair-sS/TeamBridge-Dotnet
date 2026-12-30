using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class UserCompetence
{
    public long Id { get; set; }
    public NiveauCompetence Niveau { get; set; }
    public int? AnneesExperience { get; set; }
    public DateTime DateAcquisition { get; set; } = DateTime.Now;
    public string? Commentaire { get; set; }

    public long UserId { get; set; }
    public User User { get; set; } = null!;
    public long CompetenceId { get; set; }
    public Competence Competence { get; set; } = null!;
}
