namespace TeamBridge.Api.DTOs.Responses;

public class CommentaireDTO
{
    public long Id { get; set; }
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
    public long AuteurId { get; set; }
    public string? AuteurNom { get; set; }
    public string? AuteurPrenom { get; set; }
    public string? AuteurPhotoUrl { get; set; }
    public long? ParentId { get; set; }
    public List<CommentaireDTO>? Reponses { get; set; }
}
