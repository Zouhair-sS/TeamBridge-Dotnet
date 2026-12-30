using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class NotificationService(
    INotificationRepository notificationRepository,
    ITacheRepository tacheRepository,
    ICurrentUser currentUser) : INotificationService
{
    public Task NotifyTacheAssignedAsync(User user, Tache tache) =>
        CreateAsync(user.Id, "Nouvelle tâche assignée",
            $"Vous avez été assigné à la tâche: {tache.Titre}{Echeance(tache)}",
            TypeNotification.TACHE_ASSIGNEE, $"/taches/{tache.Id}");

    public async Task NotifyTacheTermineeAsync(Tache tache)
    {
        if (tache.Projet.ResponsableId is { } responsableId)
        {
            await CreateAsync(responsableId, "Tâche terminée",
                $"La tâche '{tache.Titre}' du projet '{tache.Projet.Nom}' a été terminée",
                TypeNotification.TACHE_TERMINEE, $"/taches/{tache.Id}");
        }
    }

    public async Task NotifyTacheStatutChangeAsync(Tache tache)
    {
        if (tache.AssigneId is { } assigneId)
        {
            await CreateAsync(assigneId, "Changement de statut",
                $"La tâche '{tache.Titre}' a changé de statut: {tache.Statut}",
                TypeNotification.TACHE_ECHEANCE, $"/taches/{tache.Id}");
        }
    }

    public async Task NotifyNewProjetAsync(Projet projet)
    {
        foreach (var participant in projet.Participants)
        {
            await CreateAsync(participant.Id, "Nouveau projet",
                $"Vous avez été ajouté au projet: {projet.Nom}",
                TypeNotification.PROJET_NOUVEAU, $"/projets/{projet.Id}");
        }
    }

    public async Task NotifyProjetTermineAsync(Projet projet)
    {
        foreach (var participant in projet.Participants)
        {
            await CreateAsync(participant.Id, "Projet terminé",
                $"Le projet '{projet.Nom}' est maintenant terminé",
                TypeNotification.PROJET_TERMINE, $"/projets/{projet.Id}");
        }
    }

    public Task NotifyAddedToProjetAsync(User user, Projet projet) =>
        CreateAsync(user.Id, "Ajout à un projet",
            $"Vous avez été ajouté au projet: {projet.Nom}",
            TypeNotification.PROJET_NOUVEAU, $"/projets/{projet.Id}");

    public async Task NotifyNewEvenementAsync(Evenement evenement)
    {
        var lieu = string.IsNullOrWhiteSpace(evenement.Lieu) ? string.Empty : $" à {evenement.Lieu}";

        foreach (var participant in evenement.Participants)
        {
            await CreateAsync(participant.Id, "Nouvel événement",
                $"Nouvel événement: {evenement.Nom} le {evenement.DateDebut:dd/MM/yyyy}{lieu}",
                TypeNotification.RAPPEL, $"/evenements/{evenement.Id}");
        }
    }

    public Task NotifyInscriptionEvenementAsync(User user, Evenement evenement) =>
        CreateAsync(user.Id, "Inscription confirmée",
            $"Vous êtes inscrit à l'événement: {evenement.Nom}",
            TypeNotification.RAPPEL, $"/evenements/{evenement.Id}");

    public async Task NotifyNewCommentAsync(Tache tache, Commentaire commentaire)
    {
        if (tache.AssigneId is { } assigneId && assigneId != commentaire.AuteurId)
        {
            var extrait = commentaire.Contenu.Length > 100 ? commentaire.Contenu[..100] : commentaire.Contenu;

            await CreateAsync(assigneId, "Nouveau commentaire",
                $"Nouveau commentaire sur la tâche '{tache.Titre}': {extrait}",
                TypeNotification.COMMENTAIRE_NOUVEAU, $"/taches/{tache.Id}");
        }
    }

    public async Task<int> SendRappelEcheancesAsync()
    {
        var aujourdhui = DateOnly.FromDateTime(DateTime.Now);
        var taches = await tacheRepository.FindDueBetweenAsync(aujourdhui, aujourdhui.AddDays(3));

        foreach (var tache in taches)
        {
            await CreateAsync(tache.AssigneId!.Value, "Rappel: échéance imminente",
                $"La tâche '{tache.Titre}' est due le {tache.DateEcheance:dd/MM/yyyy}",
                TypeNotification.RAPPEL, $"/taches/{tache.Id}");
        }

        return taches.Count;
    }

    public async Task<List<NotificationDTO>> GetUnreadAsync(long userId)
    {
        currentUser.EnsureSelfOrAdmin(userId);
        return (await notificationRepository.FindUnreadByUserAsync(userId)).Select(n => n.ToDto()).ToList();
    }

    public async Task<List<NotificationDTO>> GetAllAsync(long userId)
    {
        currentUser.EnsureSelfOrAdmin(userId);
        return (await notificationRepository.FindByUserAsync(userId)).Select(n => n.ToDto()).ToList();
    }

    public async Task MarkAsReadAsync(long notificationId)
    {
        var notification = await notificationRepository.FindByIdAsync(notificationId)
            ?? throw new ResourceNotFoundException("Notification", notificationId);

        currentUser.EnsureSelfOrAdmin(notification.UserId);
        notification.Lu = true;
        await notificationRepository.UpdateAsync(notification);
    }

    public async Task MarkAllAsReadAsync(long userId)
    {
        currentUser.EnsureSelfOrAdmin(userId);
        await notificationRepository.MarkAllAsReadAsync(userId);
    }

    private static string Echeance(Tache tache) =>
        tache.DateEcheance is { } date ? $" (échéance: {date:dd/MM/yyyy})" : string.Empty;

    private Task CreateAsync(long userId, string titre, string message, TypeNotification type, string lien) =>
        notificationRepository.AddAsync(new Notification
        {
            UserId = userId,
            Titre = titre,
            Message = message,
            Type = type,
            Lien = lien
        });
}
