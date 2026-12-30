using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class EvenementService(
    IEvenementRepository evenementRepository,
    IProjetRepository projetRepository,
    IUserRepository userRepository,
    INotificationService notificationService,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : IEvenementService
{
    public async Task<List<EvenementDTO>> FindAllAsync() => ToDtos(await evenementRepository.FindAllAsync());

    public async Task<EvenementDTO> FindByIdAsync(long id) => (await GetEvenementAsync(id)).ToDto();

    public async Task<List<EvenementDTO>> FindProchainsAsync() =>
        ToDtos(await evenementRepository.FindProchainsAsync(DateTime.Now));

    public async Task<List<EvenementDTO>> FindByProjetAsync(long projetId) =>
        ToDtos(await evenementRepository.FindByProjetAsync(projetId));

    public async Task<List<EvenementDTO>> FindByParticipantAsync(long userId) =>
        ToDtos(await evenementRepository.FindByParticipantAsync(userId));

    public async Task<List<EvenementDTO>> FindBetweenAsync(DateTime debut, DateTime fin)
    {
        ValidateDates(debut, fin);
        return ToDtos(await evenementRepository.FindBetweenAsync(debut, fin));
    }

    public async Task<EvenementDTO> CreateEvenementAsync(EvenementCreateRequest request)
    {
        ValidateDates(request.DateDebut!.Value, request.DateFin);
        var projet = request.ProjetId is { } projetId ? await GetProjetAsync(projetId) : null;
        var participants = await userRepository.FindAllByIdsAsync(request.ParticipantsIds ?? []);
        ValidateCapacite(request.CapaciteMax, participants.Count);

        var evenement = await evenementRepository.AddAsync(new Evenement
        {
            Nom = request.Nom!.Trim(),
            Type = request.Type!.Value,
            DateDebut = request.DateDebut.Value,
            DateFin = request.DateFin,
            Lieu = request.Lieu,
            Description = request.Description,
            CapaciteMax = request.CapaciteMax,
            Projet = projet,
            Participants = participants
        });

        await notificationService.NotifyNewEvenementAsync(evenement);
        await historiqueService.LogActionAsync(TypeAction.CREATE, "Evenement", evenement.Id,
            nouvellesValeurs: $"Création de l'événement: {evenement.Nom}");

        return evenement.ToDto();
    }

    public async Task<EvenementDTO> UpdateEvenementAsync(long id, EvenementUpdateRequest request)
    {
        var evenement = await GetEvenementAsync(id);

        if (request.Nom is not null) evenement.Nom = request.Nom.Trim();
        if (request.Type is { } type) evenement.Type = type;
        if (request.DateDebut is { } dateDebut) evenement.DateDebut = dateDebut;
        if (request.DateFin is not null) evenement.DateFin = request.DateFin;
        if (request.Lieu is not null) evenement.Lieu = request.Lieu;
        if (request.Description is not null) evenement.Description = request.Description;
        if (request.CapaciteMax is not null) evenement.CapaciteMax = request.CapaciteMax;
        if (request.ProjetId is { } projetId) evenement.Projet = await GetProjetAsync(projetId);

        ValidateDates(evenement.DateDebut, evenement.DateFin);
        ValidateCapacite(evenement.CapaciteMax, evenement.Participants.Count);

        await evenementRepository.UpdateAsync(evenement);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Evenement", id,
            nouvellesValeurs: $"Mise à jour de l'événement: {evenement.Nom}");

        return evenement.ToDto();
    }

    public async Task DeleteEvenementAsync(long id)
    {
        var evenement = await GetEvenementAsync(id);
        await evenementRepository.DeleteAsync(evenement);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Evenement", id,
            $"Suppression de l'événement: {evenement.Nom}");
    }

    public async Task InscrireParticipantAsync(long evenementId, long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        var evenement = await GetEvenementAsync(evenementId);
        var user = await GetUserAsync(userId);

        if (evenement.DateDebut < DateTime.Now)
        {
            throw new BusinessRuleException("Impossible de s'inscrire à un événement passé", "PAST_EVENT");
        }

        if (evenement.Participants.Any(p => p.Id == userId))
        {
            throw new BusinessRuleException("L'utilisateur est déjà inscrit", "ALREADY_REGISTERED");
        }

        if (evenement.Participants.Count >= evenement.CapaciteMax)
        {
            throw new BusinessRuleException("L'événement est complet", "EVENT_FULL");
        }

        evenement.Participants.Add(user);
        await evenementRepository.UpdateAsync(evenement);
        await notificationService.NotifyInscriptionEvenementAsync(user, evenement);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_ADDED, "Evenement", evenementId,
            nouvellesValeurs: $"Inscription de: {user.Email}");
    }

    public async Task DesinscrireParticipantAsync(long evenementId, long userId)
    {
        currentUser.EnsureSelfOrManager(userId);
        var evenement = await GetEvenementAsync(evenementId);

        var participant = evenement.Participants.FirstOrDefault(p => p.Id == userId)
            ?? throw new BusinessRuleException("L'utilisateur n'est pas inscrit", "NOT_REGISTERED");

        evenement.Participants.Remove(participant);
        await evenementRepository.UpdateAsync(evenement);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_REMOVED, "Evenement", evenementId,
            nouvellesValeurs: $"Désinscription de: {participant.Email}");
    }

    public async Task<EvenementStatsDTO> GetStatsAsync()
    {
        var evenements = await evenementRepository.FindAllAsync();
        var maintenant = DateTime.Now;
        var totalParticipants = evenements.Sum(e => e.Participants.Count);

        return new EvenementStatsDTO
        {
            NbTotalEvenements = evenements.Count,
            NbProchainsEvenements = evenements.Count(e => e.DateDebut > maintenant),
            NbEvenementsPasse = evenements.Count(e => e.DateFin < maintenant),
            TotalParticipants = totalParticipants,
            NbParType = evenements.GroupBy(e => e.Type.ToString()).ToDictionary(g => g.Key, g => g.Count()),
            MoyenneParticipantsParEvenement = evenements.Count == 0 ? 0 : (double)totalParticipants / evenements.Count
        };
    }

    private async Task<Evenement> GetEvenementAsync(long id) =>
        await evenementRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Événement", id);

    private async Task<Projet> GetProjetAsync(long id) =>
        await projetRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Projet", id);

    private async Task<User> GetUserAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Utilisateur", id);

    private static void ValidateDates(DateTime debut, DateTime? fin)
    {
        if (debut > fin)
        {
            throw new BusinessRuleException("La date de début ne peut pas être après la date de fin", "INVALID_DATES");
        }
    }

    private static void ValidateCapacite(int? capaciteMax, int nbParticipants)
    {
        if (nbParticipants > capaciteMax)
        {
            throw new BusinessRuleException(
                $"La capacité maximale est inférieure au nombre de participants ({nbParticipants})", "INVALID_CAPACITY");
        }
    }

    private static List<EvenementDTO> ToDtos(List<Evenement> evenements) => evenements.Select(e => e.ToDto()).ToList();
}
