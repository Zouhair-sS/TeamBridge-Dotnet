using System.ComponentModel.DataAnnotations;

namespace TeamBridge.Api.DTOs.Requests;

public class CompetenceCreateRequest
{
    [Required(ErrorMessage = "Le nom de la compétence est obligatoire")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères")]
    public string? Nom { get; set; }

    [StringLength(255, ErrorMessage = "La description ne peut pas dépasser 255 caractères")]
    public string? Description { get; set; }

    [StringLength(50, ErrorMessage = "La catégorie ne peut pas dépasser 50 caractères")]
    public string? Categorie { get; set; }
}
