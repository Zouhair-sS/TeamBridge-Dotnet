using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class HistoriqueService(
    IHistoriqueRepository historiqueRepository,
    IUserRepository userRepository,
    ICurrentUser currentUser) : IHistoriqueService
{
    public async Task LogActionAsync(TypeAction action, string entite, long entiteId, string? anciennesValeurs = null, string? nouvellesValeurs = null, long? utilisateurId = null)
    {
        await historiqueRepository.AddAsync(new HistoriqueAction
        {
            Action = action.ToString(),
            Entite = entite,
            EntiteId = entiteId,
            AnciennesValeurs = anciennesValeurs,
            NouvellesValeurs = nouvellesValeurs,
            UtilisateurId = utilisateurId ?? currentUser.IdOrNull,
            IpAdresse = currentUser.IpAdresse
        });
    }

    public async Task<List<HistoriqueActionDTO>> GetByEntiteAsync(string entite, long entiteId) =>
        ToDtos(await historiqueRepository.FindByEntiteAsync(entite, entiteId));

    public async Task<List<HistoriqueActionDTO>> GetByUtilisateurAsync(long utilisateurId)
    {
        if (await userRepository.FindByIdAsync(utilisateurId) is null)
        {
            throw new ResourceNotFoundException("Utilisateur", utilisateurId);
        }

        return ToDtos(await historiqueRepository.FindByUtilisateurAsync(utilisateurId));
    }

    public async Task<List<HistoriqueActionDTO>> GetByActionAsync(TypeAction action) =>
        ToDtos(await historiqueRepository.FindByActionAsync(action.ToString()));

    public async Task<List<HistoriqueActionDTO>> GetRecentsAsync(int limite) =>
        ToDtos(await historiqueRepository.FindRecentsAsync(Math.Clamp(limite, 1, 500)));

    public async Task<List<HistoriqueActionDTO>> GetByPeriodeAsync(DateTime debut, DateTime fin)
    {
        if (debut > fin)
        {
            throw new BusinessRuleException("La date de début ne peut pas être après la date de fin", "INVALID_DATES");
        }

        return ToDtos(await historiqueRepository.FindBetweenAsync(debut, fin));
    }

    public async Task<HistoriqueStatsDTO> GetStatsAsync()
    {
        var historiques = await historiqueRepository.FindAllAsync();
        var maintenant = DateTime.Now;

        return new HistoriqueStatsDTO
        {
            TotalActions = historiques.Count,
            ActionsLast30Days = historiques.Count(h => h.DateAction > maintenant.AddDays(-30)),
            ActionsToday = historiques.Count(h => h.DateAction >= maintenant.Date),
            ActionsParType = historiques.GroupBy(h => h.Action).ToDictionary(g => g.Key, g => g.Count()),
            ActionsParEntite = historiques.GroupBy(h => h.Entite).ToDictionary(g => g.Key, g => g.Count()),
            TopUtilisateurs = historiques
                .Where(h => h.Utilisateur is not null)
                .GroupBy(h => h.Utilisateur!.Email)
                .OrderByDescending(g => g.Count())
                .Take(10)
                .ToDictionary(g => g.Key, g => g.Count())
        };
    }

    private static List<HistoriqueActionDTO> ToDtos(List<HistoriqueAction> historiques) =>
        historiques.Select(h => h.ToDto()).ToList();
}
