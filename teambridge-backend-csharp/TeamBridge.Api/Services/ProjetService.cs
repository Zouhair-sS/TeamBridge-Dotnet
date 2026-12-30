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

public class ProjetService(
    IProjetRepository projetRepository,
    ITacheRepository tacheRepository,
    IUserRepository userRepository,
    IEquipeRepository equipeRepository,
    IEvenementRepository evenementRepository,
    IFichierRepository fichierRepository,
    IFichierStorage fichierStorage,
    INotificationService notificationService,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : IProjetService
{
    public async Task<List<ProjetDTO>> FindAllAsync() => ToDtos(await FindVisibleProjetsAsync());

    public async Task<ProjetDTO> FindByIdAsync(long id) => (await GetProjetAsync(id)).ToDto();

    public async Task<List<ProjetDTO>> FindByStatutAsync(StatutProjet statut) =>
        ToDtos(await projetRepository.FindByStatutAsync(statut));

    public async Task<List<ProjetDTO>> FindByResponsableAsync(long responsableId) =>
        ToDtos(await projetRepository.FindByResponsableAsync(responsableId));

    public async Task<List<ProjetDTO>> FindLateAsync() =>
        ToDtos(await projetRepository.FindLateAsync(Aujourdhui));

    public async Task<ProjetDTO> CreateProjetAsync(ProjetCreateRequest request)
    {
        var responsable = await GetResponsableAsync(request.ResponsableId!.Value);
        var equipe = request.EquipeId is { } equipeId ? await GetEquipeAsync(equipeId) : null;
        ValidateDates(request.DateDebut, request.DateFinPrevue);

        var projet = await projetRepository.AddAsync(new Projet
        {
            Nom = request.Nom!.Trim(),
            Description = request.Description,
            DateDebut = request.DateDebut,
            DateFinPrevue = request.DateFinPrevue,
            BudgetPrevu = request.BudgetPrevu ?? 0,
            BudgetConsomme = request.BudgetConsomme ?? 0,
            Responsable = responsable,
            Equipe = equipe,
            Statut = request.Statut ?? StatutProjet.IDEE,
            Participants = await userRepository.FindAllByIdsAsync(request.ParticipantsIds ?? [])
        });

        await notificationService.NotifyNewProjetAsync(projet);
        await historiqueService.LogActionAsync(TypeAction.CREATE, "Projet", projet.Id,
            nouvellesValeurs: $"Création du projet: {projet.Nom}");

        return projet.ToDto();
    }

    public async Task<ProjetDTO> UpdateProjetAsync(long id, ProjetUpdateRequest request)
    {
        var projet = await GetProjetAsync(id);
        var ancienEtat = CaptureEtat(projet);
        var vientDeTerminer = false;

        if (request.Nom is not null) projet.Nom = request.Nom.Trim();
        if (request.Description is not null) projet.Description = request.Description;
        if (request.DateDebut is not null) projet.DateDebut = request.DateDebut;
        if (request.DateFinPrevue is not null) projet.DateFinPrevue = request.DateFinPrevue;
        if (request.BudgetPrevu is { } budgetPrevu) projet.BudgetPrevu = budgetPrevu;
        if (request.BudgetConsomme is { } budgetConsomme) projet.BudgetConsomme = budgetConsomme;
        ValidateDates(projet.DateDebut, projet.DateFinPrevue);

        if (request.Statut is { } statut)
        {
            ValidateStatutTransition(projet.Statut, statut);
            vientDeTerminer = statut == StatutProjet.TERMINE && projet.Statut != StatutProjet.TERMINE;
            projet.Statut = statut;
        }

        if (request.ResponsableId is { } responsableId) projet.Responsable = await GetResponsableAsync(responsableId);
        if (request.EquipeId is { } equipeId) projet.Equipe = await GetEquipeAsync(equipeId);

        await projetRepository.UpdateAsync(projet);

        if (vientDeTerminer)
        {
            await notificationService.NotifyProjetTermineAsync(projet);
        }

        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Projet", id, ancienEtat, CaptureEtat(projet));

        return projet.ToDto();
    }

    public async Task DeleteProjetAsync(long id)
    {
        var projet = await GetProjetAsync(id);

        if (projet.Taches.Any(t => t.Statut != StatutTache.TERMINEE))
        {
            throw new BusinessRuleException(
                "Impossible de supprimer un projet avec des tâches non terminées", "PROJECT_HAS_ACTIVE_TASKS");
        }

        var fichiers = await fichierRepository.FindAllOfProjetAsync(id);

        foreach (var fichier in fichiers)
        {
            await fichierRepository.DeleteAsync(fichier);
        }

        await projetRepository.DeleteAsync(projet);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Projet", id, CaptureEtat(projet));
        fichierStorage.Delete(fichiers.Select(f => f.NomStockage));
    }

    public async Task AddParticipantAsync(long projetId, long userId)
    {
        var projet = await GetProjetAsync(projetId);
        var user = await GetUserAsync(userId);

        if (projet.Participants.Any(p => p.Id == userId))
        {
            throw new BusinessRuleException("L'utilisateur est déjà participant", "USER_ALREADY_PARTICIPANT");
        }

        projet.Participants.Add(user);
        await projetRepository.UpdateAsync(projet);
        await notificationService.NotifyAddedToProjetAsync(user, projet);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_ADDED, "Projet", projetId,
            nouvellesValeurs: $"Ajout du participant: {user.Email}");
    }

    public async Task RemoveParticipantAsync(long projetId, long userId)
    {
        var projet = await GetProjetAsync(projetId);
        var user = await GetUserAsync(userId);

        if (projet.ResponsableId == userId)
        {
            throw new BusinessRuleException("Impossible de retirer le responsable du projet", "CANNOT_REMOVE_RESPONSABLE");
        }

        if (projet.Participants.All(p => p.Id != userId))
        {
            throw new BusinessRuleException("L'utilisateur n'est pas participant", "USER_NOT_PARTICIPANT");
        }

        if (projet.Taches.Any(t => t.AssigneId == userId && t.Statut != StatutTache.TERMINEE))
        {
            throw new BusinessRuleException(
                "Impossible de retirer un participant avec des tâches non terminées", "USER_HAS_ACTIVE_TASKS");
        }

        projet.Participants.Remove(user);
        await projetRepository.UpdateAsync(projet);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_REMOVED, "Projet", projetId,
            nouvellesValeurs: $"Retrait du participant: {user.Email}");
    }

    public async Task<BudgetSuiviDTO> GetBudgetSuiviAsync(long projetId)
    {
        var projet = await GetProjetAsync(projetId);
        var restant = projet.BudgetPrevu - projet.BudgetConsomme;

        return new BudgetSuiviDTO
        {
            ProjetId = projet.Id,
            ProjetNom = projet.Nom,
            BudgetPrevu = projet.BudgetPrevu,
            BudgetConsomme = projet.BudgetConsomme,
            BudgetRestant = restant,
            PourcentageConsomme = DtoMapper.Pourcentage(projet.BudgetConsomme, projet.BudgetPrevu),
            Alerte = restant < 0,
            MessageAlerte = restant < 0 ? $"Budget dépassé de {-restant:F2}" : null
        };
    }

    public async Task<DashboardStatsDTO> GetDashboardStatsAsync()
    {
        var projets = await FindVisibleProjetsAsync();
        var taches = await FindVisibleTachesAsync();
        var budgetPrevu = projets.Sum(p => p.BudgetPrevu);
        var budgetConsomme = projets.Sum(p => p.BudgetConsomme);

        return new DashboardStatsDTO
        {
            NbUtilisateurs = currentUser.IsAdmin ? await userRepository.CountAsync() : 0,
            NbProjets = projets.Count,
            NbProjetsEnCours = projets.Count(p => p.Statut == StatutProjet.EN_COURS),
            NbProjetsTermines = projets.Count(p => p.Statut == StatutProjet.TERMINE),
            NbProjetsEnRetard = projets.Count(p => p.DateFinPrevue < Aujourdhui && p.Statut != StatutProjet.TERMINE),
            NbTaches = taches.Count,
            NbTachesTerminees = taches.Count(t => t.Statut == StatutTache.TERMINEE),
            NbTachesEnRetard = taches.Count(t => t.DateEcheance < Aujourdhui && t.Statut != StatutTache.TERMINEE),
            BudgetTotalPrevu = budgetPrevu,
            BudgetTotalConsomme = budgetConsomme,
            PourcentageBudgetGlobal = DtoMapper.Pourcentage(budgetConsomme, budgetPrevu),
            NbEvenementsAVenir = await evenementRepository.CountProchainsAsync(DateTime.Now),
            ProjetsParStatut = projets.GroupBy(p => p.Statut.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            TachesParPriorite = taches.GroupBy(t => t.Priorite.ToString()).ToDictionary(g => g.Key, g => g.Count())
        };
    }

    public async Task<List<UserResumeDTO>> GetMembresAsync(long projetId)
    {
        var projet = await GetProjetAsync(projetId);
        List<User?> membres = [projet.Responsable, .. projet.Participants, projet.Equipe?.Chef, .. projet.Equipe?.Membres ?? []];

        return membres.OfType<User>().DistinctBy(m => m.Id).Select(m => m.ToResumeDto()).ToList();
    }

    private Task<List<Projet>> FindVisibleProjetsAsync() =>
        currentUser.IsAdmin ? projetRepository.FindAllAsync() : projetRepository.FindByUserRelatedAsync(currentUser.Id);

    private Task<List<Tache>> FindVisibleTachesAsync() => currentUser.Role switch
    {
        Role.ADMIN => tacheRepository.FindAllAsync(),
        Role.RESPONSABLE => tacheRepository.FindByUserRelatedAsync(currentUser.Id),
        _ => tacheRepository.FindByAssigneAsync(currentUser.Id)
    };

    private async Task<Projet> GetProjetAsync(long id) =>
        await projetRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Projet", id);

    private async Task<User> GetUserAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Utilisateur", id);

    private async Task<User> GetResponsableAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Responsable", id);

    private async Task<Equipe> GetEquipeAsync(long id) =>
        await equipeRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Équipe", id);

    private static void ValidateDates(DateOnly? debut, DateOnly? fin)
    {
        if (debut > fin)
        {
            throw new BusinessRuleException("La date de début ne peut pas être après la date de fin", "INVALID_DATES");
        }
    }

    private static void ValidateStatutTransition(StatutProjet ancien, StatutProjet nouveau)
    {
        if (ancien == StatutProjet.TERMINE && nouveau != StatutProjet.TERMINE)
        {
            throw new BusinessRuleException("Un projet terminé ne peut pas être réouvert", "INVALID_STATUS_TRANSITION");
        }

        if (ancien == StatutProjet.SUSPENDU && nouveau == StatutProjet.IDEE)
        {
            throw new BusinessRuleException("Un projet suspendu ne peut pas repasser à l'état 'Idée'", "INVALID_STATUS_TRANSITION");
        }
    }

    private static DateOnly Aujourdhui => DateOnly.FromDateTime(DateTime.Now);

    private static List<ProjetDTO> ToDtos(List<Projet> projets) => projets.Select(p => p.ToDto()).ToList();

    private static string CaptureEtat(Projet projet) =>
        JsonSerializer.Serialize(new { nom = projet.Nom, statut = projet.Statut.ToString(), budgetPrevu = projet.BudgetPrevu });
}
