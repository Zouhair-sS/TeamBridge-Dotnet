namespace TeamBridge.Api.DTOs.Responses;

public class EquipeDTO
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Departement { get; set; }
    public DateTime DateCreation { get; set; }
    public long? ChefId { get; set; }
    public string? ChefNom { get; set; }
    public string? ChefPrenom { get; set; }
    public int NbMembres { get; set; }
    public int NbProjets { get; set; }
}
