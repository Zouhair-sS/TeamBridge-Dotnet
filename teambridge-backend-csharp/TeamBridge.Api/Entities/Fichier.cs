namespace TeamBridge.Api.Entities;

public class Fichier
{
    public long Id { get; set; }
    public string NomOriginal { get; set; } = string.Empty;
    public string NomStockage { get; set; } = string.Empty;
    public string Chemin { get; set; } = string.Empty;
    public string TypeMime { get; set; } = string.Empty;
    public long Taille { get; set; }
    public DateTime DateUpload { get; set; } = DateTime.Now;

    public long? UploadParId { get; set; }
    public User? UploadPar { get; set; }
    public long? ProjetId { get; set; }
    public Projet? Projet { get; set; }
    public long? TacheId { get; set; }
    public Tache? Tache { get; set; }
}
