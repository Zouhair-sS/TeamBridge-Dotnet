using System.ComponentModel.DataAnnotations;

namespace TeamBridge.Api.DTOs.Requests;

public class EquipeCreateRequest
{
    [Required(ErrorMessage = "Le nom de l'équipe est obligatoire")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères")]
    public string? Nom { get; set; }

    [StringLength(255, ErrorMessage = "La description ne peut pas dépasser 255 caractères")]
    public string? Description { get; set; }

    [StringLength(50, ErrorMessage = "Le département ne peut pas dépasser 50 caractères")]
    public string? Departement { get; set; }

    public long? ChefId { get; set; }

    public List<long>? MembresIds { get; set; }
}
