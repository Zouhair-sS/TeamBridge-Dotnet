using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Entities;

public class User
{
    public long Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    public string? PhotoUrl { get; set; }
    public string? Poste { get; set; }
    public string? Bio { get; set; }
    public Role Role { get; set; } = Role.MEMBRE;
    public DateTime DateInscription { get; set; } = DateTime.Now;
    public DateTime? DerniereConnexion { get; set; }
    public bool Actif { get; set; } = true;

    public List<Projet> ProjetsResponsable { get; set; } = [];
    public List<Projet> ProjetsParticipant { get; set; } = [];
    public List<Tache> TachesAssignees { get; set; } = [];
    public List<Evenement> Evenements { get; set; } = [];
    public List<Equipe> Equipes { get; set; } = [];
    public List<Equipe> EquipesChef { get; set; } = [];
    public List<UserCompetence> UserCompetences { get; set; } = [];
    public List<Commentaire> Commentaires { get; set; } = [];
    public List<Notification> Notifications { get; set; } = [];

    public string NomComplet => $"{Nom} {Prenom}";
}
