using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;
using TeamBridge.Api.Security;

namespace TeamBridge.Api.Services;

public class EquipeService(
    IEquipeRepository equipeRepository,
    IUserRepository userRepository,
    IHistoriqueService historiqueService,
    ICurrentUser currentUser) : IEquipeService
{
    public async Task<List<EquipeDTO>> FindAllAsync() => ToDtos(currentUser.IsAdmin
        ? await equipeRepository.FindAllAsync()
        : await equipeRepository.FindByUserRelatedAsync(currentUser.Id));

    public async Task<EquipeDTO> FindByIdAsync(long id) => (await GetEquipeAsync(id)).ToDto();

    public async Task<List<EquipeDTO>> FindByChefAsync(long chefId) => ToDtos(await equipeRepository.FindByChefAsync(chefId));

    public async Task<List<EquipeDTO>> FindByMembreAsync(long userId) => ToDtos(await equipeRepository.FindByMembreAsync(userId));

    public async Task<List<EquipeDTO>> FindSansChefAsync() => ToDtos(await equipeRepository.FindSansChefAsync());

    public async Task<EquipeDTO> CreateEquipeAsync(EquipeCreateRequest request)
    {
        var nom = request.Nom!.Trim();

        if (await equipeRepository.ExistsByNomAsync(nom))
        {
            throw new BusinessRuleException("Une équipe avec ce nom existe déjà", "DUPLICATE_NAME");
        }

        var chef = request.ChefId is { } chefId ? await GetChefAsync(chefId) : null;
        var membres = await GetMembresDemandesAsync(request.MembresIds);

        if (chef is not null && membres.All(m => m.Id != chef.Id))
        {
            membres.Insert(0, chef);
        }

        var equipe = await equipeRepository.AddAsync(new Equipe
        {
            Nom = nom,
            Description = request.Description,
            Departement = request.Departement,
            Chef = chef,
            Membres = membres
        });

        await historiqueService.LogActionAsync(TypeAction.CREATE, "Equipe", equipe.Id,
            nouvellesValeurs: $"Création de l'équipe: {equipe.Nom}");

        return equipe.ToDto();
    }

    public async Task<EquipeDTO> UpdateEquipeAsync(long id, EquipeUpdateRequest request)
    {
        var equipe = await GetEquipeAsync(id);

        if (request.Nom is not null)
        {
            var nom = request.Nom.Trim();

            if (!nom.Equals(equipe.Nom, StringComparison.OrdinalIgnoreCase) && await equipeRepository.ExistsByNomAsync(nom))
            {
                throw new BusinessRuleException("Une équipe avec ce nom existe déjà", "DUPLICATE_NAME");
            }

            equipe.Nom = nom;
        }

        if (request.Description is not null) equipe.Description = request.Description;
        if (request.Departement is not null) equipe.Departement = request.Departement;

        var nouveauxMembres = await GetMembresDemandesAsync(request.MembresIds);

        if (request.ChefId is { } chefId && chefId != equipe.ChefId)
        {
            equipe.Chef = await GetChefAsync(chefId);
            nouveauxMembres.Add(equipe.Chef);
        }

        foreach (var membre in nouveauxMembres.Where(n => equipe.Membres.All(m => m.Id != n.Id)).DistinctBy(n => n.Id).ToList())
        {
            equipe.Membres.Add(membre);
        }

        await equipeRepository.UpdateAsync(equipe);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Equipe", id,
            nouvellesValeurs: $"Mise à jour de l'équipe: {equipe.Nom}");

        return equipe.ToDto();
    }

    public async Task DeleteEquipeAsync(long id)
    {
        var equipe = await GetEquipeAsync(id);

        if (equipe.Projets.Any(p => p.Statut != StatutProjet.TERMINE))
        {
            throw new BusinessRuleException(
                "Impossible de supprimer une équipe avec des projets actifs", "EQUIPE_HAS_ACTIVE_PROJECTS");
        }

        await equipeRepository.DeleteAsync(equipe);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Equipe", id, $"Suppression de l'équipe: {equipe.Nom}");
    }

    public async Task<List<UserResumeDTO>> GetMembresAsync(long equipeId) =>
        (await GetEquipeAsync(equipeId)).Membres.Select(m => m.ToResumeDto()).ToList();

    public async Task AddMembreAsync(long equipeId, long userId)
    {
        var equipe = await GetEquipeAsync(equipeId);
        var user = await GetUserAsync(userId);

        if (equipe.Membres.Any(m => m.Id == userId))
        {
            throw new BusinessRuleException("L'utilisateur est déjà membre", "USER_ALREADY_MEMBER");
        }

        equipe.Membres.Add(user);
        await equipeRepository.UpdateAsync(equipe);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_ADDED, "Equipe", equipeId,
            nouvellesValeurs: $"Ajout du membre: {user.Email}");
    }

    public async Task RemoveMembreAsync(long equipeId, long userId)
    {
        var equipe = await GetEquipeAsync(equipeId);

        if (equipe.ChefId == userId)
        {
            throw new BusinessRuleException("Impossible de retirer le chef de l'équipe", "CANNOT_REMOVE_CHEF");
        }

        var membre = equipe.Membres.FirstOrDefault(m => m.Id == userId)
            ?? throw new BusinessRuleException("L'utilisateur n'est pas membre", "USER_NOT_MEMBER");

        equipe.Membres.Remove(membre);
        await equipeRepository.UpdateAsync(equipe);
        await historiqueService.LogActionAsync(TypeAction.MEMBER_REMOVED, "Equipe", equipeId,
            nouvellesValeurs: $"Retrait du membre: {membre.Email}");
    }

    public async Task SetChefAsync(long equipeId, long userId)
    {
        var equipe = await GetEquipeAsync(equipeId);

        equipe.Chef = equipe.Membres.FirstOrDefault(m => m.Id == userId)
            ?? throw new BusinessRuleException("Le chef doit être membre de l'équipe", "CHEF_NOT_MEMBER");

        await equipeRepository.UpdateAsync(equipe);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Equipe", equipeId,
            nouvellesValeurs: $"Nouveau chef: {equipe.Chef.Email}");
    }

    public async Task<EquipeStatsDTO> GetStatsAsync(long equipeId)
    {
        var equipe = await equipeRepository.FindByIdWithStatsAsync(equipeId)
            ?? throw new ResourceNotFoundException("Équipe", equipeId);

        return new EquipeStatsDTO
        {
            EquipeId = equipe.Id,
            EquipeNom = equipe.Nom,
            NbMembres = equipe.Membres.Count,
            NbProjets = equipe.Projets.Count,
            NbProjetsActifs = equipe.Projets.Count(p => p.Statut == StatutProjet.EN_COURS),
            NbTachesTerminees = equipe.Projets.SelectMany(p => p.Taches).Count(t => t.Statut == StatutTache.TERMINEE),
            Competences = equipe.Membres.SelectMany(m => m.UserCompetences).Select(uc => uc.Competence.Nom).Distinct().ToList(),
            RepartitionRoles = equipe.Membres.GroupBy(m => m.Role.ToString()).ToDictionary(g => g.Key, g => g.Count())
        };
    }

    private async Task<Equipe> GetEquipeAsync(long id) =>
        await equipeRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Équipe", id);

    private async Task<User> GetUserAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Utilisateur", id);

    private async Task<User> GetChefAsync(long id) =>
        await userRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Chef", id);

    private async Task<List<User>> GetMembresDemandesAsync(List<long>? ids)
    {
        var demandes = (ids ?? []).Distinct().ToList();
        var membres = await userRepository.FindAllByIdsAsync(demandes);

        return membres.Count == demandes.Count
            ? membres
            : throw new ResourceNotFoundException("Certains membres demandés n'existent pas");
    }

    private static List<EquipeDTO> ToDtos(List<Equipe> equipes) => equipes.Select(e => e.ToDto()).ToList();
}
