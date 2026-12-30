using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class ProjetDTO
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFinPrevue { get; set; }
    public decimal BudgetPrevu { get; set; }
    public decimal BudgetConsomme { get; set; }
    public double PourcentageBudget { get; set; }
    public long? ResponsableId { get; set; }
    public string? ResponsableNom { get; set; }
    public long? EquipeId { get; set; }
    public string? EquipeNom { get; set; }
    public StatutProjet Statut { get; set; }
    public int NbTaches { get; set; }
    public int NbTachesTerminees { get; set; }
    public int NbParticipants { get; set; }
    public bool EstEnRetard { get; set; }
}
