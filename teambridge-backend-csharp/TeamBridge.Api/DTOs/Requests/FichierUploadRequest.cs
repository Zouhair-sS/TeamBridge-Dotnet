using System.ComponentModel.DataAnnotations;

namespace TeamBridge.Api.DTOs.Requests;

public class FichierUploadRequest
{
    [Required(ErrorMessage = "Le fichier est obligatoire")]
    public IFormFile? File { get; set; }

    public long? ProjetId { get; set; }

    public long? TacheId { get; set; }
}
