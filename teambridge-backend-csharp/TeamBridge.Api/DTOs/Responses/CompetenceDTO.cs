namespace TeamBridge.Api.DTOs.Responses;

public class CompetenceDTO
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Categorie { get; set; }
    public int NbUtilisateurs { get; set; }
}
