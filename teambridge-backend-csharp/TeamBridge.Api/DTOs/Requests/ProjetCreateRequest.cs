using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class ProjetCreateRequest
{
    [Required(ErrorMessage = "Le nom du projet est obligatoire")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères")]
    public string? Nom { get; set; }

    [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères")]
    public string? Description { get; set; }

    public DateOnly? DateDebut { get; set; }

    public DateOnly? DateFinPrevue { get; set; }

    [Range(0.01, 9999999999999.0, ErrorMessage = "Le budget prévu doit être positif")]
    public decimal? BudgetPrevu { get; set; }

    [Range(0, 9999999999999.0, ErrorMessage = "Le budget consommé ne peut pas être négatif")]
    public decimal? BudgetConsomme { get; set; }

    [Required(ErrorMessage = "Le responsable est obligatoire")]
    public long? ResponsableId { get; set; }

    public long? EquipeId { get; set; }

    public StatutProjet? Statut { get; set; }

    public List<long>? ParticipantsIds { get; set; }
}
