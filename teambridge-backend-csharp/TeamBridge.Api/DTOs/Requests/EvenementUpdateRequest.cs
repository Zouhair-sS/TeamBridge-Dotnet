using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class EvenementUpdateRequest
{
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 100 caractères")]
    public string? Nom { get; set; }

    public TypeEvenement? Type { get; set; }

    public DateTime? DateDebut { get; set; }

    public DateTime? DateFin { get; set; }

    [StringLength(200, ErrorMessage = "Le lieu ne peut pas dépasser 200 caractères")]
    public string? Lieu { get; set; }

    [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères")]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La capacité maximale doit être positive")]
    public int? CapaciteMax { get; set; }

    public long? ProjetId { get; set; }
}
