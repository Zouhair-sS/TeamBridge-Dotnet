using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Responses;

public class TacheDTO
{
    public long Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DateEcheance { get; set; }
    public Priorite Priorite { get; set; }
    public StatutTache Statut { get; set; }
    public long ProjetId { get; set; }
    public string? ProjetNom { get; set; }
    public long? AssigneId { get; set; }
    public string? AssigneNom { get; set; }
    public string? AssignePrenom { get; set; }
    public DateTime DateCreation { get; set; }
    public int NbCommentaires { get; set; }
    public int NbFichiers { get; set; }
    public List<CommentaireDTO> CommentairesRecents { get; set; } = [];
    public List<CompetenceRequiseDTO> CompetencesRequises { get; set; } = [];
    public bool EstEnRetard { get; set; }
    public int? JoursRestants { get; set; }
}
