namespace TeamBridge.Api.DTOs.Responses;

public class EquipeStatsDTO
{
    public long EquipeId { get; set; }
    public string EquipeNom { get; set; } = string.Empty;
    public int NbMembres { get; set; }
    public int NbProjets { get; set; }
    public int NbProjetsActifs { get; set; }
    public int NbTachesTerminees { get; set; }
    public List<string> Competences { get; set; } = [];
    public Dictionary<string, int> RepartitionRoles { get; set; } = [];
}
