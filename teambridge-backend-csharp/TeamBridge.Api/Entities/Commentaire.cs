namespace TeamBridge.Api.Entities;

public class Commentaire
{
    public long Id { get; set; }
    public string Contenu { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; } = DateTime.Now;

    public long TacheId { get; set; }
    public Tache Tache { get; set; } = null!;
    public long AuteurId { get; set; }
    public User Auteur { get; set; } = null!;
    public long? ParentId { get; set; }
    public Commentaire? Parent { get; set; }
    public List<Commentaire> Reponses { get; set; } = [];
}
