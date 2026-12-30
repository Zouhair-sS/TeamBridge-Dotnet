using System.Globalization;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.DTOs;

public static class DtoMapper
{
    public static UserDTO ToDto(this User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Nom = user.Nom,
        Prenom = user.Prenom,
        Telephone = user.Telephone,
        Adresse = user.Adresse,
        PhotoUrl = user.PhotoUrl,
        Role = user.Role,
        Poste = user.Poste,
        Bio = user.Bio,
        DateInscription = user.DateInscription,
        DerniereConnexion = user.DerniereConnexion
    };

    public static UserResumeDTO ToResumeDto(this User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Nom = user.Nom,
        Prenom = user.Prenom,
        PhotoUrl = user.PhotoUrl,
        Role = user.Role,
        Poste = user.Poste
    };

    public static ProjetDTO ToDto(this Projet projet) => new()
    {
        Id = projet.Id,
        Nom = projet.Nom,
        Description = projet.Description,
        DateDebut = projet.DateDebut,
        DateFinPrevue = projet.DateFinPrevue,
        BudgetPrevu = projet.BudgetPrevu,
        BudgetConsomme = projet.BudgetConsomme,
        PourcentageBudget = Pourcentage(projet.BudgetConsomme, projet.BudgetPrevu),
        ResponsableId = projet.ResponsableId,
        ResponsableNom = projet.Responsable?.NomComplet,
        EquipeId = projet.EquipeId,
        EquipeNom = projet.Equipe?.Nom,
        Statut = projet.Statut,
        NbTaches = projet.Taches.Count,
        NbTachesTerminees = projet.Taches.Count(t => t.Statut == StatutTache.TERMINEE),
        NbParticipants = projet.Participants.Count,
        EstEnRetard = projet.DateFinPrevue < Aujourdhui && projet.Statut != StatutProjet.TERMINE
    };

    public static TacheDTO ToDto(this Tache tache)
    {
        var enRetard = tache.DateEcheance < Aujourdhui && tache.Statut != StatutTache.TERMINEE;

        return new TacheDTO
        {
            Id = tache.Id,
            Titre = tache.Titre,
            Description = tache.Description,
            DateEcheance = tache.DateEcheance,
            Priorite = tache.Priorite,
            Statut = tache.Statut,
            ProjetId = tache.ProjetId,
            ProjetNom = tache.Projet.Nom,
            AssigneId = tache.AssigneId,
            AssigneNom = tache.Assigne?.Nom,
            AssignePrenom = tache.Assigne?.Prenom,
            DateCreation = tache.DateCreation,
            NbCommentaires = tache.Commentaires.Count,
            NbFichiers = tache.Fichiers.Count,
            CommentairesRecents = tache.Commentaires
                .OrderByDescending(c => c.DateCreation)
                .Take(5)
                .Select(c => c.ToDto(avecReponses: false))
                .ToList(),
            CompetencesRequises = tache.CompetencesRequises
                .OrderBy(c => c.Priorite)
                .Select(c => c.ToDto())
                .ToList(),
            EstEnRetard = enRetard,
            JoursRestants = tache.DateEcheance is { } echeance && !enRetard
                ? echeance.DayNumber - Aujourdhui.DayNumber
                : null
        };
    }

    public static CompetenceRequiseDTO ToDto(this CompetenceRequise requise) => new()
    {
        Id = requise.Id,
        TacheId = requise.TacheId,
        CompetenceId = requise.CompetenceId,
        CompetenceNom = requise.Competence.Nom,
        CompetenceCategorie = requise.Competence.Categorie,
        NiveauMinimum = requise.NiveauMinimum,
        Priorite = requise.Priorite
    };

    public static CommentaireDTO ToDto(this Commentaire commentaire, bool avecReponses = true) => new()
    {
        Id = commentaire.Id,
        Contenu = commentaire.Contenu,
        DateCreation = commentaire.DateCreation,
        AuteurId = commentaire.AuteurId,
        AuteurNom = commentaire.Auteur.Nom,
        AuteurPrenom = commentaire.Auteur.Prenom,
        AuteurPhotoUrl = commentaire.Auteur.PhotoUrl,
        ParentId = commentaire.ParentId,
        Reponses = avecReponses
            ? commentaire.Reponses.OrderBy(r => r.DateCreation).Select(r => r.ToDto()).ToList()
            : null
    };

    public static EquipeDTO ToDto(this Equipe equipe) => new()
    {
        Id = equipe.Id,
        Nom = equipe.Nom,
        Description = equipe.Description,
        Departement = equipe.Departement,
        DateCreation = equipe.DateCreation,
        ChefId = equipe.ChefId,
        ChefNom = equipe.Chef?.Nom,
        ChefPrenom = equipe.Chef?.Prenom,
        NbMembres = equipe.Membres.Count,
        NbProjets = equipe.Projets.Count
    };

    public static EvenementDTO ToDto(this Evenement evenement) => new()
    {
        Id = evenement.Id,
        Nom = evenement.Nom,
        Type = evenement.Type,
        DateDebut = evenement.DateDebut,
        DateFin = evenement.DateFin,
        Lieu = evenement.Lieu,
        Description = evenement.Description,
        CapaciteMax = evenement.CapaciteMax,
        ProjetId = evenement.ProjetId,
        ProjetNom = evenement.Projet?.Nom,
        NbParticipants = evenement.Participants.Count,
        ParticipantsRecents = evenement.Participants.Take(10).Select(p => p.ToResumeDto()).ToList(),
        EstComplet = evenement.Participants.Count >= evenement.CapaciteMax,
        EstPasse = evenement.DateFin < DateTime.Now
    };

    public static CompetenceDTO ToDto(this Competence competence) => new()
    {
        Id = competence.Id,
        Nom = competence.Nom,
        Description = competence.Description,
        Categorie = competence.Categorie,
        NbUtilisateurs = competence.UserCompetences.Count
    };

    public static UserCompetenceDTO ToDto(this UserCompetence userCompetence) => new()
    {
        Id = userCompetence.Id,
        CompetenceId = userCompetence.CompetenceId,
        CompetenceNom = userCompetence.Competence.Nom,
        CompetenceCategorie = userCompetence.Competence.Categorie,
        Niveau = userCompetence.Niveau,
        AnneesExperience = userCompetence.AnneesExperience,
        Commentaire = userCompetence.Commentaire,
        NiveauLibelle = userCompetence.Niveau.Libelle()
    };

    public static NotificationDTO ToDto(this Notification notification) => new()
    {
        Id = notification.Id,
        Titre = notification.Titre,
        Message = notification.Message,
        Type = notification.Type,
        Lien = notification.Lien,
        Lu = notification.Lu,
        DateCreation = notification.DateCreation
    };

    public static FichierDTO ToDto(this Fichier fichier) => new()
    {
        Id = fichier.Id,
        NomOriginal = fichier.NomOriginal,
        TypeMime = fichier.TypeMime,
        Taille = fichier.Taille,
        TailleLisible = TailleLisible(fichier.Taille),
        DateUpload = fichier.DateUpload,
        UploadParId = fichier.UploadParId,
        UploadParNom = fichier.UploadPar?.NomComplet,
        ProjetId = fichier.ProjetId,
        ProjetNom = fichier.Projet?.Nom,
        TacheId = fichier.TacheId,
        TacheTitre = fichier.Tache?.Titre
    };

    public static HistoriqueActionDTO ToDto(this HistoriqueAction historique) => new()
    {
        Id = historique.Id,
        Action = historique.Action,
        Entite = historique.Entite,
        EntiteId = historique.EntiteId,
        AnciennesValeurs = historique.AnciennesValeurs,
        NouvellesValeurs = historique.NouvellesValeurs,
        DateAction = historique.DateAction,
        UtilisateurId = historique.UtilisateurId,
        UtilisateurNom = historique.Utilisateur?.NomComplet ?? "Système",
        UtilisateurEmail = historique.Utilisateur?.Email,
        IpAdresse = historique.IpAdresse
    };

    public static double Pourcentage(decimal valeur, decimal total) =>
        total > 0 ? (double)(valeur / total * 100) : 0;

    public static string TailleLisible(long taille) => taille switch
    {
        < 1024 => $"{taille} B",
        < 1024 * 1024 => string.Create(CultureInfo.InvariantCulture, $"{taille / 1024.0:F2} KB"),
        _ => string.Create(CultureInfo.InvariantCulture, $"{taille / (1024.0 * 1024.0):F2} MB")
    };

    private static DateOnly Aujourdhui => DateOnly.FromDateTime(DateTime.Now);
}
