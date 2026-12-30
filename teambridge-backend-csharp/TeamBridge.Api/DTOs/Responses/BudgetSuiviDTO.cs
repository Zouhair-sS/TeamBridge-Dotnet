namespace TeamBridge.Api.DTOs.Responses;

public class BudgetSuiviDTO
{
    public long ProjetId { get; set; }
    public string ProjetNom { get; set; } = string.Empty;
    public decimal BudgetPrevu { get; set; }
    public decimal BudgetConsomme { get; set; }
    public decimal BudgetRestant { get; set; }
    public double PourcentageConsomme { get; set; }
    public bool Alerte { get; set; }
    public string? MessageAlerte { get; set; }
}
