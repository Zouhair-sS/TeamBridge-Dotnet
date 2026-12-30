using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Data;

public class DataSeeder(AppDbContext db, IConfiguration configuration, ILogger<DataSeeder> logger)
{
    private string _demoPassword = string.Empty;

    public async Task SeedAsync()
    {
        if (!configuration.GetValue<bool>("Seed:Enabled") || await db.Users.AnyAsync())
        {
            return;
        }

        _demoPassword = BCrypt.Net.BCrypt.HashPassword(GetRequired("Seed:DemoPassword"));
        SeedDemoData(CreateAdmin());
        await db.SaveChangesAsync();
        logger.LogInformation("Données de démonstration créées");
    }

    private User CreateAdmin()
    {
        var admin = AddUser(GetRequired("Seed:AdminEmail"), "Ismail", "Hanin", Role.ADMIN, "Administrateur Principal",
            "+212 6 00 11 22 33", "Administrateur de la plateforme TeamBridge.");
        admin.Password = BCrypt.Net.BCrypt.HashPassword(GetRequired("Seed:AdminPassword"));
        return admin;
    }

    private void SeedDemoData(User admin)
    {
        var debutJour = DateTime.Today;
        var jour = DateOnly.FromDateTime(debutJour);

        var sara = AddUser(
            "sara.bennani@teambridge.ma", "Bennani", "Sara",
            Role.RESPONSABLE, "Cheffe de Projet Digital",
            "+212 6 11 22 33 44",
            "Responsable des projets numériques et de la coordination technique."
        );
        var karim = AddUser(
            "karim.alami@teambridge.ma", "Alami", "Karim",
            Role.RESPONSABLE, "Coordinateur Événementiel",
            "+212 6 22 33 44 55",
            "Pilote les événements associatifs, partenariats et campagnes."
        );
        var amine = AddUser(
            "amine.tazi@teambridge.ma", "Tazi", "Amine",
            Role.MEMBRE, "Développeur Full-Stack",
            "+212 6 33 44 55 66",
            "Développeur C#/ASP.NET Core et Angular passionné par les outils collaboratifs."
        );
        var salma = AddUser(
            "salma.idrissi@teambridge.ma", "Idrissi", "Salma",
            Role.MEMBRE, "Designer UI/UX",
            "+212 6 44 55 66 77",
            "Conçoit les interfaces, maquettes et supports visuels de l'association."
        );
        var youssef = AddUser(
            "youssef.mansouri@teambridge.ma", "Mansouri", "Youssef",
            Role.MEMBRE, "Chargé de Communication",
            "+212 6 55 66 77 88",
            "Anime les réseaux sociaux, la rédaction et les campagnes d'adhésion."
        );
        var nadia = AddUser(
            "nadia.chraibi@teambridge.ma", "Chraibi", "Nadia",
            Role.MEMBRE, "Trésorière & Logistique",
            "+212 6 66 77 88 99",
            "Gère le suivi budgétaire, les achats et la logistique des événements."
        );

        var cCsharp = AddCompetence("C# / ASP.NET Core", "Technique", "Développement backend REST et EF Core");
        var cAngular = AddCompetence("Angular / TypeScript", "Technique", "Développement frontend SPA moderne");
        var cUiUx = AddCompetence("UI/UX Design", "Design", "Prototypage Figma et ergonomie web");
        var cSql = AddCompetence("MySQL & Modélisation", "Technique", "Conception de bases de données relationnelles");
        var cGestion = AddCompetence("Gestion de Projet", "Management", "Planification, suivi et pilotage d'équipes");
        var cComm = AddCompetence("Communication Digitale", "Communication", "Réseaux sociaux, contenu et relations membres");
        var cBudget = AddCompetence("Gestion Budgétaire", "Finance", "Suivi des budgets prévisionnels et dépenses");
        var cLogistique = AddCompetence("Logistique Événementielle", "Organisation", "Organisation de conférences, ateliers et sorties");

        AddUserCompetence(sara, cGestion, NiveauCompetence.EXPERT, 5, "Certification Agile & pilotage associatif");
        AddUserCompetence(sara, cCsharp, NiveauCompetence.CONFIRME, 3, "Architecture backend");
        AddUserCompetence(karim, cGestion, NiveauCompetence.CONFIRME, 4, "Coordination d'équipes terrain");
        AddUserCompetence(karim, cLogistique, NiveauCompetence.EXPERT, 6, "Organisation de forums annuels");
        AddUserCompetence(karim, cComm, NiveauCompetence.CONFIRME, 4, "Relations partenaires");
        AddUserCompetence(amine, cCsharp, NiveauCompetence.EXPERT, 4, "ASP.NET Core, JWT, EF Core");
        AddUserCompetence(amine, cAngular, NiveauCompetence.CONFIRME, 3, "Angular 21 & RxJS");
        AddUserCompetence(amine, cSql, NiveauCompetence.CONFIRME, 3, "Optimisation MySQL");
        AddUserCompetence(salma, cUiUx, NiveauCompetence.EXPERT, 4, "Design system & maquettes");
        AddUserCompetence(salma, cAngular, NiveauCompetence.INTERMEDIAIRE, 2, "Intégration HTML/SCSS");
        AddUserCompetence(youssef, cComm, NiveauCompetence.EXPERT, 5, "Campagnes digitales");
        AddUserCompetence(youssef, cLogistique, NiveauCompetence.INTERMEDIAIRE, 2, "Accueil & animation");
        AddUserCompetence(nadia, cBudget, NiveauCompetence.EXPERT, 6, "Contrôle budgétaire associatif");
        AddUserCompetence(nadia, cLogistique, NiveauCompetence.CONFIRME, 4, "Fournisseurs & salles");

        List<User> techMembers = [sara, amine, salma];

        var eqTech = AddEquipe(
            "Équipe Tech & Digital",
            "Développement des outils numériques et du portail associatif.",
            "Informatique",
            sara,
            techMembers
        );

        var eqComm = AddEquipe(
            "Équipe Communication & Design",
            "Identité visuelle, réseaux sociaux et campagnes d'adhésion.",
            "Communication",
            karim,
            [karim, salma, youssef]
        );

        var eqLogistique = AddEquipe(
            "Équipe Logistique & Finance",
            "Budget, partenariats et organisation matérielle des événements.",
            "Administration",
            sara,
            [sara, nadia, karim]
        );

        List<User> portailParticipants = [amine, salma, nadia];

        var pPortail = AddProjet(
            "Refonte Portail Associatif",
            "Modernisation de la plateforme de gestion des membres, tâches et compétences.",
            jour.AddDays(-25),
            jour.AddDays(35),
            15000m,
            8200m,
            sara,
            StatutProjet.EN_COURS,
            eqTech,
            portailParticipants
        );

        var pForum = AddProjet(
            "Forum Annuel des Jeunes 2026",
            "Grande rencontre annuelle réunissant 200 participants, ateliers et intervenants.",
            jour.AddDays(-15),
            jour.AddDays(45),
            25000m,
            14500m,
            karim,
            StatutProjet.EN_COURS,
            eqLogistique,
            [youssef, nadia, salma]
        );

        var pCampagne = AddProjet(
            "Campagne Adhésion Printemps",
            "Campagne digitale et affiches pour recruter de nouveaux bénévoles.",
            jour.AddDays(5),
            jour.AddDays(60),
            6000m,
            500m,
            karim,
            StatutProjet.IDEE,
            eqComm,
            [youssef, salma]
        );

        var pAtelier = AddProjet(
            "Atelier Initiation Code & Design",
            "Cycle de 3 ateliers gratuits d'initiation au web pour les nouveaux membres.",
            jour.AddDays(-60),
            jour.AddDays(-10),
            4000m,
            3650m,
            sara,
            StatutProjet.TERMINE,
            eqTech,
            [amine, salma]
        );

        var t1 = AddTache(
            "Développer l'API d'assignation des projets",
            "Permettre d'ajouter/retirer des participants et consulter les membres d'un projet.",
            jour.AddDays(7),
            Priorite.HAUTE,
            StatutTache.TERMINEE,
            pPortail,
            amine
        );
        AddCompetenceRequise(t1, cCsharp, NiveauCompetence.CONFIRME, 1);

        var t2 = AddTache(
            "Intégrer le tableau Kanban des tâches",
            "Afficher les 4 colonnes et permettre le changement de statut en temps réel.",
            jour.AddDays(4),
            Priorite.HAUTE,
            StatutTache.A_VALIDER,
            pPortail,
            amine
        );
        AddCompetenceRequise(t2, cAngular, NiveauCompetence.CONFIRME, 1);

        var t3 = AddTache(
            "Concevoir les maquettes du tableau de bord",
            "Design responsive Bootstrap 5 avec graphiques Chart.js pour les KPIs.",
            jour.AddDays(10),
            Priorite.MOYENNE,
            StatutTache.EN_COURS,
            pPortail,
            salma
        );
        AddCompetenceRequise(t3, cUiUx, NiveauCompetence.CONFIRME, 1);

        var t4 = AddTache(
            "Finaliser le schéma de base MySQL",
            "Vérifier les index et contraintes pour la mise en production.",
            jour.AddDays(-2),
            Priorite.HAUTE,
            StatutTache.EN_COURS,
            pPortail,
            amine
        );
        AddCompetenceRequise(t4, cSql, NiveauCompetence.INTERMEDIAIRE, 2);

        var t5 = AddTache(
            "Valider le budget traiteur et sonorisation",
            "Comparer 3 devis prestataires et mettre à jour le budget consommé.",
            jour.AddDays(6),
            Priorite.HAUTE,
            StatutTache.EN_COURS,
            pForum,
            nadia
        );
        AddCompetenceRequise(t5, cBudget, NiveauCompetence.CONFIRME, 1);

        var t6 = AddTache(
            "Créer les visuels d'invitation du Forum",
            "Bannière réseaux sociaux et affiche A3 imprimable.",
            jour.AddDays(12),
            Priorite.MOYENNE,
            StatutTache.A_FAIRE,
            pForum,
            salma
        );
        AddCompetenceRequise(t6, cUiUx, NiveauCompetence.INTERMEDIAIRE, 1);

        var t7 = AddTache(
            "Publier le planning éditorial LinkedIn & Instagram",
            "Préparer 8 publications pour annoncer les intervenants.",
            jour.AddDays(15),
            Priorite.BASSE,
            StatutTache.A_FAIRE,
            pCampagne,
            youssef
        );
        AddCompetenceRequise(t7, cComm, NiveauCompetence.CONFIRME, 1);

        AddTache(
            "Rédiger le bilan pédagogique de l'atelier",
            "Synthèse des retours participants et dépenses réelles.",
            jour.AddDays(-12),
            Priorite.MOYENNE,
            StatutTache.TERMINEE,
            pAtelier,
            sara
        );

        var c1 = AddCommentaire(t2, amine, "Le Kanban est prêt pour la revue, les transitions de statut sont branchées.", null);
        AddCommentaire(t2, sara, "Super travail Amine ! Je teste la validation cet après-midi.", c1);
        AddCommentaire(t5, nadia, "Deux devis reçus sur trois, j'attends le dernier demain matin.", null);

        AddEvenement(
            "Réunion Sprint Hebdomadaire Tech",
            TypeEvenement.REUNION,
            debutJour.AddDays(2).AddHours(10),
            debutJour.AddDays(2).AddHours(11.5),
            "Salle Visio / Google Meet",
            "Point d'avancement sur le portail associatif et revue des tâches en cours.",
            20,
            pPortail,
            [sara, amine, salma]
        );
        AddEvenement(
            "Forum Annuel des Jeunes 2026",
            TypeEvenement.MANIFESTATION,
            debutJour.AddDays(20).AddHours(9),
            debutJour.AddDays(20).AddHours(18),
            "Centre Culturel - Grand Amphithéâtre",
            "Conférences, tables rondes et stands associatifs ouverts au public.",
            200,
            pForum,
            [karim, youssef, nadia, salma, admin]
        );
        AddEvenement(
            "Formation Gestion de Projet & Agile",
            TypeEvenement.FORMATION,
            debutJour.AddDays(8).AddHours(14),
            debutJour.AddDays(8).AddHours(17),
            "Siège TeamBridge - Salle B",
            "Atelier pratique pour les responsables et nouveaux membres.",
            15,
            null,
            [sara, amine, nadia]
        );
        AddEvenement(
            "Team Building & Sortie Cohésion",
            TypeEvenement.SORTIE,
            debutJour.AddDays(14).AddHours(11),
            debutJour.AddDays(14).AddHours(16),
            "Parc Urbain",
            "Moment convivial entre toutes les équipes de l'association.",
            40,
            null,
            [admin, sara, karim, amine, salma, youssef, nadia]
        );

        AddNotification(admin, "Nouveau projet lancé", "Le projet 'Refonte Portail Associatif' est en cours.", TypeNotification.PROJET_NOUVEAU, "/projets", false);
        AddNotification(admin, "Tâche à valider", "Amine Tazi a passé 'Intégrer le tableau Kanban des tâches' en validation.", TypeNotification.TACHE_TERMINEE, "/taches", false);
        AddNotification(amine, "Tâche assignée", "Vous avez été assigné à 'Intégrer le tableau Kanban des tâches'.", TypeNotification.TACHE_ASSIGNEE, "/taches", false);
        AddNotification(salma, "Nouveau projet", "Vous participez au projet 'Refonte Portail Associatif'.", TypeNotification.PROJET_NOUVEAU, "/projets", false);
        AddNotification(nadia, "Rappel budget", "Validation du devis traiteur pour le Forum Annuel 2026.", TypeNotification.RAPPEL, "/projets", true);
    }

    private string GetRequired(string cle) =>
        configuration[cle] ?? throw new InvalidOperationException($"Configuration manquante : {cle}");

    private User AddUser(string email, string nom, string prenom, Role role, string poste, string telephone, string bio) =>
        db.Users.Add(new User
        {
            Email = email,
            Password = _demoPassword,
            Nom = nom,
            Prenom = prenom,
            Role = role,
            Poste = poste,
            Telephone = telephone,
            Bio = bio
        }).Entity;

    private Competence AddCompetence(string nom, string categorie, string description) =>
        db.Competences.Add(new Competence { Nom = nom, Categorie = categorie, Description = description }).Entity;

    private void AddUserCompetence(User user, Competence competence, NiveauCompetence niveau, int annees, string commentaire) =>
        db.UserCompetences.Add(new UserCompetence
        {
            User = user,
            Competence = competence,
            Niveau = niveau,
            AnneesExperience = annees,
            Commentaire = commentaire
        });

    private Equipe AddEquipe(string nom, string description, string departement, User chef, List<User> membres) =>
        db.Equipes.Add(new Equipe
        {
            Nom = nom,
            Description = description,
            Departement = departement,
            Chef = chef,
            Membres = membres
        }).Entity;

    private Projet AddProjet(string nom, string description, DateOnly debut, DateOnly fin, decimal budgetPrevu,
        decimal budgetConsomme, User responsable, StatutProjet statut, Equipe equipe, List<User> participants) =>
        db.Projets.Add(new Projet
        {
            Nom = nom,
            Description = description,
            DateDebut = debut,
            DateFinPrevue = fin,
            BudgetPrevu = budgetPrevu,
            BudgetConsomme = budgetConsomme,
            Responsable = responsable,
            Statut = statut,
            Equipe = equipe,
            Participants = participants
        }).Entity;

    private Tache AddTache(string titre, string description, DateOnly echeance, Priorite priorite, StatutTache statut,
        Projet projet, User assigne) =>
        db.Taches.Add(new Tache
        {
            Titre = titre,
            Description = description,
            DateEcheance = echeance,
            Priorite = priorite,
            Statut = statut,
            Projet = projet,
            Assigne = assigne
        }).Entity;

    private static void AddCompetenceRequise(Tache tache, Competence competence, NiveauCompetence minimum, int priorite) =>
        tache.AddCompetenceRequise(new CompetenceRequise { Competence = competence, NiveauMinimum = minimum, Priorite = priorite });

    private Commentaire AddCommentaire(Tache tache, User auteur, string contenu, Commentaire? parent) =>
        db.Commentaires.Add(new Commentaire { Tache = tache, Auteur = auteur, Contenu = contenu, Parent = parent }).Entity;

    private void AddEvenement(string nom, TypeEvenement type, DateTime debut, DateTime fin, string lieu, string description,
        int capaciteMax, Projet? projet, List<User> participants) =>
        db.Evenements.Add(new Evenement
        {
            Nom = nom,
            Type = type,
            DateDebut = debut,
            DateFin = fin,
            Lieu = lieu,
            Description = description,
            CapaciteMax = capaciteMax,
            Projet = projet,
            Participants = participants
        });

    private void AddNotification(User user, string titre, string message, TypeNotification type, string lien, bool lu) =>
        db.Notifications.Add(new Notification
        {
            User = user,
            Titre = titre,
            Message = message,
            Type = type,
            Lien = lien,
            Lu = lu
        });
}
