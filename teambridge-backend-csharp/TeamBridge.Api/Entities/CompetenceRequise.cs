using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class CompetenceRequise
{
    public long Id { get; set; }
    public NiveauCompetence NiveauMinimum { get; set; }
    public int? Priorite { get; set; }

    public long TacheId { get; set; }
    public Tache Tache { get; set; } = null!;
    public long CompetenceId { get; set; }
    public Competence Competence { get; set; } = null!;
}
