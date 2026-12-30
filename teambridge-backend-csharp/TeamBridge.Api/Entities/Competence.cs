namespace TeamBridge.Api.Entities;

public class Competence
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Categorie { get; set; }

    public List<UserCompetence> UserCompetences { get; set; } = [];
}
