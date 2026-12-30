namespace TeamBridge.Api.DTOs.Responses;

public class DashboardStatsDTO
{
    public int NbUtilisateurs { get; set; }
    public int NbProjets { get; set; }
    public int NbProjetsEnCours { get; set; }
    public int NbProjetsTermines { get; set; }
    public int NbProjetsEnRetard { get; set; }
    public int NbTaches { get; set; }
    public int NbTachesTerminees { get; set; }
    public int NbTachesEnRetard { get; set; }
    public decimal BudgetTotalPrevu { get; set; }
    public decimal BudgetTotalConsomme { get; set; }
    public double PourcentageBudgetGlobal { get; set; }
    public int NbEvenementsAVenir { get; set; }
    public Dictionary<string, int> ProjetsParStatut { get; set; } = [];
    public Dictionary<string, int> TachesParPriorite { get; set; } = [];
}
