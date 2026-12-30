using System.Text.Json;
using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class TacheService(
    ITacheRepository tacheRepository,
    IProjetRepository projetRepository,
    IUserRepository userRepository,
    ICompetenceRepository competenceRepository,
    IFichierStorage fichierStorage,
    INotificationService notificationService,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : ITacheService
{
    public async Task<List<TacheDTO>> FindAllAsync() => ToDtos(currentUser.Role switch
    {
        Role.ADMIN => await tacheRepository.FindAllAsync(),
        Role.RESPONSABLE => await tacheRepository.FindByUserRelatedAsync(currentUser.Id),
        _ => await tacheRepository.FindByAssigneAsync(currentUser.Id)
    });

    public async Task<TacheDTO> FindByIdAsync(long id) => (await GetTacheAsync(id)).ToDto();

    public async Task<List<TacheDTO>> FindByProjetAsync(long projetId) =>
        ToDtos(await tacheRepository.FindByProjetAsync(projetId));

    public async Task<List<TacheDTO>> FindByAssigneAsync(long assigneId) =>
        ToDtos(await tacheRepository.FindByAssigneAsync(assigneId));

    public async Task<List<TacheDTO>> FindLateAsync() =>
        ToDtos(await tacheRepository.FindLateAsync(DateOnly.FromDateTime(DateTime.Now)));

    public async Task<TacheDTO> CreateTacheAsync(TacheCreateRequest request)
    {
        var projet = await GetProjetAsync(request.ProjetId!.Value);
        var assigne = request.AssigneId is { } assigneId ? await GetAssigneAsync(assigneId, projet) : null;

        var tache = new Tache
        {
            Titre = request.Titre!.Trim(),
            Description = request.Description,
            DateEcheance = request.DateEcheance,
            Priorite = request.Priorite ?? Priorite.MOYENNE,
            Statut = request.Statut ?? StatutTache.A_FAIRE,
            Projet = projet,
            Assigne = assigne
        };

        foreach (var requise in request.CompetencesRequises ?? [])
        {
            tache.AddCompetenceRequise(new CompetenceRequise
            {
                Competence = await competenceRepository.FindByIdAsync(requise.CompetenceId!.Value)
                    ?? throw new ResourceNotFoundException("Compétence", requise.CompetenceId.Value),
                NiveauMinimum = requise.NiveauMinimum!.Value,
                Priorite = requise.Priorite ?? 1
            });
        }

        await tacheRepository.AddAsync(tache);

        if (assigne is not null)
        {
            await notificationService.NotifyTacheAssignedAsync(assigne, tache);
        }

        await historiqueService.LogActionAsync(TypeAction.CREATE, "Tache", tache.Id,
            nouvellesValeurs: $"Création de la tâche: {tache.Titre}");

        return tache.ToDto();
    }

    public async Task<TacheDTO> UpdateTacheAsync(long id, TacheUpdateRequest request)
    {
        var tache = await GetTacheAsync(id);
        EnsureCanUpdate(tache, request);
        var ancienEtat = CaptureEtat(tache);

        if (request.Titre is not null) tache.Titre = request.Titre.Trim();
        if (request.Description is not null) tache.Description = request.Description;
        if (request.DateEcheance is not null) tache.DateEcheance = request.DateEcheance;
        if (request.Priorite is { } priorite) tache.Priorite = priorite;

        if (request.Statut is { } statut && statut != tache.Statut)
        {
            ValidateStatutTransition(tache.Statut, statut);
            tache.Statut = statut;

            if (statut == StatutTache.TERMINEE)
            {
                await notificationService.NotifyTacheTermineeAsync(tache);
            }
        }

        if (request.AssigneId is { } assigneId && assigneId != tache.AssigneId)
        {
            var assigne = await GetAssigneAsync(assigneId, await GetProjetAsync(tache.ProjetId));
            tache.Assigne = assigne;
            await notificationService.NotifyTacheAssignedAsync(assigne, tache);
        }

        await tacheRepository.UpdateAsync(tache);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Tache", id, ancienEtat, CaptureEtat(tache));

        return tache.ToDto();
    }

    public async Task<TacheDTO> ChangeStatutAsync(long id, StatutTache nouveauStatut)
    {
        var tache = await GetTacheAsync(id);
        EnsureCanUpdate(tache, new TacheUpdateRequest { Statut = nouveauStatut });

        if (tache.Statut == nouveauStatut)
        {
            return tache.ToDto();
        }

        var ancienStatut = tache.Statut;
        ValidateStatutTransition(ancienStatut, nouveauStatut);
        tache.Statut = nouveauStatut;
        await tacheRepository.UpdateAsync(tache);

        await notificationService.NotifyTacheStatutChangeAsync(tache);

        if (nouveauStatut == StatutTache.TERMINEE)
        {
            await notificationService.NotifyTacheTermineeAsync(tache);
        }

        await historiqueService.LogActionAsync(TypeAction.STATUS_CHANGE, "Tache", id,
            ancienStatut.ToString(), nouveauStatut.ToString());

        return tache.ToDto();
    }

    public async Task DeleteTacheAsync(long id)
    {
        var tache = await GetTacheAsync(id);
        var ancienEtat = CaptureEtat(tache);
        var fichiers = tache.Fichiers.Select(f => f.NomStockage).ToList();

        await tacheRepository.DeleteAsync(tache);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Tache", id, ancienEtat);
        fichierStorage.Delete(fichiers);
    }

    public async Task<List<UserResumeDTO>> SuggestAssigneesAsync(long tacheId)
    {
        var tache = await GetTacheAsync(tacheId);
        var projet = await GetProjetAsync(tache.ProjetId);
        List<User?> candidats = [.. projet.Participants, projet.Responsable, .. projet.Equipe?.Membres ?? []];

        return candidats.OfType<User>().DistinctBy(c => c.Id).Select(c => c.ToResumeDto()).ToList();
    }

    private void EnsureCanUpdate(Tache tache, TacheUpdateRequest request)
    {
        if (currentUser.IsManager)
        {
            return;
        }

        if (tache.AssigneId != currentUser.Id)
        {
            throw new ForbiddenException("Vous ne pouvez modifier que les tâches qui vous sont assignées");
        }

        var autreChampModifie =
            (request.Titre is not null && request.Titre.Trim() != tache.Titre)
            || (request.Description is not null && request.Description != (tache.Description ?? string.Empty))
            || (request.DateEcheance is not null && request.DateEcheance != tache.DateEcheance)
            || (request.Priorite is not null && request.Priorite != tache.Priorite)
            || (request.AssigneId is not null && request.AssigneId != tache.AssigneId);

        if (autreChampModifie)
        {
            throw new ForbiddenException("Un membre peut seulement changer le statut de sa tâche");
        }
    }

    private async Task<Tache> GetTacheAsync(long id) =>
        await tacheRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Tâche", id);

    private async Task<Projet> GetProjetAsync(long id) =>
        await projetRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Projet", id);

    private async Task<User> GetAssigneAsync(long userId, Projet projet)
    {
        var user = await userRepository.FindByIdAsync(userId) ?? throw new ResourceNotFoundException("Utilisateur", userId);

        if (!projet.EstMembre(userId))
        {
            throw new BusinessRuleException(
                "L'utilisateur assigné doit être membre du projet ou de son équipe", "USER_NOT_IN_PROJECT");
        }

        return user;
    }

    private static void ValidateStatutTransition(StatutTache ancien, StatutTache nouveau)
    {
        if (ancien == StatutTache.TERMINEE && nouveau != StatutTache.TERMINEE)
        {
            throw new BusinessRuleException("Une tâche terminée ne peut pas être réouverte", "INVALID_STATUS_TRANSITION");
        }

        if (ancien == StatutTache.A_VALIDER && nouveau == StatutTache.A_FAIRE)
        {
            throw new BusinessRuleException("Une tâche en validation ne peut pas revenir à 'À faire'", "INVALID_STATUS_TRANSITION");
        }
    }

    private static List<TacheDTO> ToDtos(List<Tache> taches) => taches.Select(t => t.ToDto()).ToList();

    private static string CaptureEtat(Tache tache) =>
        JsonSerializer.Serialize(new { titre = tache.Titre, statut = tache.Statut.ToString(), priorite = tache.Priorite.ToString() });
}
