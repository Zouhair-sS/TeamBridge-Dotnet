using System.ComponentModel.DataAnnotations;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs.Requests;

public class CompetenceRequiseRequest
{
    [Required(ErrorMessage = "La compétence est obligatoire")]
    public long? CompetenceId { get; set; }

    [Required(ErrorMessage = "Le niveau minimum est obligatoire")]
    public NiveauCompetence? NiveauMinimum { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La priorité doit être au moins 1")]
    public int? Priorite { get; set; }
}
