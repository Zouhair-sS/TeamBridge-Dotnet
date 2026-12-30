using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class Projet
{
    public long Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateOnly? DateDebut { get; set; }
    public DateOnly? DateFinPrevue { get; set; }
    public decimal BudgetPrevu { get; set; }
    public decimal BudgetConsomme { get; set; }
    public StatutProjet Statut { get; set; } = StatutProjet.IDEE;

    public long? ResponsableId { get; set; }
    public User? Responsable { get; set; }
    public long? EquipeId { get; set; }
    public Equipe? Equipe { get; set; }
    public List<User> Participants { get; set; } = [];
    public List<Tache> Taches { get; set; } = [];
    public List<Evenement> Evenements { get; set; } = [];
    public List<Fichier> Fichiers { get; set; } = [];

    public bool EstMembre(long userId) =>
        ResponsableId == userId
        || Participants.Any(p => p.Id == userId)
        || Equipe?.ChefId == userId
        || Equipe?.Membres.Any(m => m.Id == userId) == true;
}
