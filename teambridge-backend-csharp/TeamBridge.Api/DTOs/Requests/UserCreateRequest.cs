using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class UserCreateRequest
{
    [Required(ErrorMessage = "L'email est obligatoire")]
    [EmailAddress(ErrorMessage = "Format d'email invalide")]
    [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Le mot de passe est obligatoire")]
    [StringLength(72, MinimumLength = 6, ErrorMessage = "Le mot de passe doit contenir entre 6 et 72 caractères")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 50 caractères")]
    public string? Nom { get; set; }

    [Required(ErrorMessage = "Le prénom est obligatoire")]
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
}
