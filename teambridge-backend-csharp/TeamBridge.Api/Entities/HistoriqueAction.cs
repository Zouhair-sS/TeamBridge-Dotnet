namespace TeamBridge.Api.Entities;

public class HistoriqueAction
{
    public long Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string Entite { get; set; } = string.Empty;
    public long? EntiteId { get; set; }
    public string? AnciennesValeurs { get; set; }
    public string? NouvellesValeurs { get; set; }
    public string? IpAdresse { get; set; }
    public DateTime DateAction { get; set; } = DateTime.Now;

    public long? UtilisateurId { get; set; }
    public User? Utilisateur { get; set; }
}
