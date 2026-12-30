using System.ComponentModel.DataAnnotations;

namespace TeamBridge.Api.DTOs.Requests;

public class CommentaireCreateRequest
{
    [Required(ErrorMessage = "Le contenu du commentaire est obligatoire")]
    [StringLength(1000, MinimumLength = 1, ErrorMessage = "Le commentaire doit contenir entre 1 et 1000 caractères")]
    public string? Contenu { get; set; }

    public long? ParentId { get; set; }
}
