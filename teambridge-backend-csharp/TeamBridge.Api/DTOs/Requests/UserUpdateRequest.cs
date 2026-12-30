using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class UserUpdateRequest
{
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
    public string? Email { get; set; }

    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères")]
    public string? Nom { get; set; }

    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 50 caractères")]
    public string? Prenom { get; set; }

    [StringLength(20, ErrorMessage = "Le téléphone ne peut pas dépasser 20 caractères")]
    public string? Telephone { get; set; }

    [StringLength(1000, ErrorMessage = "L'adresse ne peut pas dépasser 1000 caractères")]
    public string? Adresse { get; set; }

    public Role? Role { get; set; }

    [StringLength(100, ErrorMessage = "Le poste ne peut pas dépasser 100 caractères")]
    public string? Poste { get; set; }

    [StringLength(1000, ErrorMessage = "La bio ne peut pas dépasser 1000 caractères")]
    public string? Bio { get; set; }

    [StringLength(255, ErrorMessage = "Le lien de la photo ne peut pas dépasser 255 caractères")]
    public string? PhotoUrl { get; set; }
}
