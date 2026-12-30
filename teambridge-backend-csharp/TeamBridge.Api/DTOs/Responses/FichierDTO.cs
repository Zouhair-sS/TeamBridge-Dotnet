namespace TeamBridge.Api.DTOs.Responses;

public class FichierDTO
{
    public long Id { get; set; }
    public string NomOriginal { get; set; } = string.Empty;
    public string TypeMime { get; set; } = string.Empty;
    public long Taille { get; set; }
    public string TailleLisible { get; set; } = string.Empty;
    public DateTime DateUpload { get; set; }
    public long? UploadParId { get; set; }
    public string? UploadParNom { get; set; }
    public long? ProjetId { get; set; }
    public string? ProjetNom { get; set; }
    public long? TacheId { get; set; }
    public string? TacheTitre { get; set; }
}
