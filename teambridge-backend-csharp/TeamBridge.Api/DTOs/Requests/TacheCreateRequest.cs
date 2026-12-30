using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class TacheCreateRequest
{
    [Required(ErrorMessage = "Le titre est obligatoire")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Le titre doit contenir entre 3 et 150 caractères")]
    public string? Titre { get; set; }

    [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères")]
    public string? Description { get; set; }

    public DateOnly? DateEcheance { get; set; }

    public Priorite? Priorite { get; set; }

    public StatutTache? Statut { get; set; }

    [Required(ErrorMessage = "Le projet est obligatoire")]
    public long? ProjetId { get; set; }

    public long? AssigneId { get; set; }

    public List<CompetenceRequiseRequest>? CompetencesRequises { get; set; }
}
