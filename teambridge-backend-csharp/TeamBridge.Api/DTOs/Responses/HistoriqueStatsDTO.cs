namespace TeamBridge.Api.DTOs.Responses;

public class HistoriqueStatsDTO
{
    public int TotalActions { get; set; }
    public int ActionsLast30Days { get; set; }
    public int ActionsToday { get; set; }
    public Dictionary<string, int> ActionsParType { get; set; } = [];
    public Dictionary<string, int> ActionsParEntite { get; set; } = [];
    public Dictionary<string, int> TopUtilisateurs { get; set; } = [];
}
