using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;

namespace TeamBridge.Api.Services;

public interface INotificationService
{
    Task NotifyTacheAssignedAsync(User user, Tache tache);
    Task NotifyTacheTermineeAsync(Tache tache);
    Task NotifyTacheStatutChangeAsync(Tache tache);
    Task NotifyNewProjetAsync(Projet projet);
    Task NotifyProjetTermineAsync(Projet projet);
    Task NotifyAddedToProjetAsync(User user, Projet projet);
    Task NotifyNewEvenementAsync(Evenement evenement);
    Task NotifyInscriptionEvenementAsync(User user, Evenement evenement);
    Task NotifyNewCommentAsync(Tache tache, Commentaire commentaire);
    Task<int> SendRappelEcheancesAsync();
    Task<List<NotificationDTO>> GetUnreadAsync(long userId);
    Task<List<NotificationDTO>> GetAllAsync(long userId);
    Task MarkAsReadAsync(long notificationId);
    Task MarkAllAsReadAsync(long userId);
}
