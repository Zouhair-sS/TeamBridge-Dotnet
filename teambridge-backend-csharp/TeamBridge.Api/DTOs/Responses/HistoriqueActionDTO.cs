namespace TeamBridge.Api.DTOs.Responses;

public class HistoriqueActionDTO
{
    public long Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Entite { get; set; } = string.Empty;
    public long? EntiteId { get; set; }
    public string? AnciennesValeurs { get; set; }
    public string? NouvellesValeurs { get; set; }
    public DateTime DateAction { get; set; }
    public long? UtilisateurId { get; set; }
    public string UtilisateurNom { get; set; } = string.Empty;
    public string? UtilisateurEmail { get; set; }
    public string? IpAdresse { get; set; }
}
