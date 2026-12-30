using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class Tache
{
    public long Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DateEcheance { get; set; }
    public Priorite Priorite { get; set; } = Priorite.MOYENNE;
    public StatutTache Statut { get; set; } = StatutTache.A_FAIRE;
    public DateTime DateCreation { get; set; } = DateTime.Now;

    public long ProjetId { get; set; }
    public Projet Projet { get; set; } = null!;
    public long? AssigneId { get; set; }
    public User? Assigne { get; set; }
    public List<CompetenceRequise> CompetencesRequises { get; set; } = [];
    public List<Commentaire> Commentaires { get; set; } = [];
    public List<Fichier> Fichiers { get; set; } = [];

    public void AddCommentaire(Commentaire commentaire)
    {
        Commentaires.Add(commentaire);
        commentaire.Tache = this;
    }

    public void RemoveCommentaire(Commentaire commentaire) => Commentaires.Remove(commentaire);

    public void AddFichier(Fichier fichier)
    {
        Fichiers.Add(fichier);
        fichier.Tache = this;
    }

    public void RemoveFichier(Fichier fichier) => Fichiers.Remove(fichier);

    public void AddCompetenceRequise(CompetenceRequise competenceRequise)
    {
        CompetencesRequises.Add(competenceRequise);
        competenceRequise.Tache = this;
    }

    public void RemoveCompetenceRequise(CompetenceRequise competenceRequise) => CompetencesRequises.Remove(competenceRequise);
}
