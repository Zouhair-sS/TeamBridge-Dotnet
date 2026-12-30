namespace TeamBridge.Api.DTOs.Responses;

public class EvenementStatsDTO
{
    public int NbTotalEvenements { get; set; }
    public int NbProchainsEvenements { get; set; }
    public int NbEvenementsPasse { get; set; }
    public int TotalParticipants { get; set; }
    public Dictionary<string, int> NbParType { get; set; } = [];
    public double MoyenneParticipantsParEvenement { get; set; }
}
