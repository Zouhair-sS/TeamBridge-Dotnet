using TeamBridge.Api.DTOs;
using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;
using TeamBridge.Api.Exceptions;
using TeamBridge.Api.Repositories;

namespace TeamBridge.Api.Services;

public class CompetenceService(
    ICompetenceRepository competenceRepository,
    IUserCompetenceRepository userCompetenceRepository,
    IHistoriqueService historiqueService) : ICompetenceService
{
    public async Task<List<CompetenceDTO>> FindAllAsync() => ToDtos(await competenceRepository.FindAllOrderByNomAsync());

    public async Task<CompetenceDTO> FindByIdAsync(long id) => (await GetCompetenceAsync(id)).ToDto();

    public async Task<CompetenceDTO> FindByNomAsync(string nom) =>
        (await competenceRepository.FindByNomAsync(nom)
            ?? throw new ResourceNotFoundException("Compétence", "nom", nom)).ToDto();

    public async Task<List<CompetenceDTO>> FindByCategorieAsync(string categorie) =>
        ToDtos(await competenceRepository.FindByCategorieAsync(categorie));

    public async Task<List<CompetenceDTO>> GetDisponiblesAsync() =>
        ToDtos((await competenceRepository.FindAllOrderByNomAsync()).Where(c => c.UserCompetences.Count == 0));

    public async Task<List<CategorieStatDTO>> GetStatsByCategorieAsync() =>
        (await competenceRepository.FindAllAsync())
            .GroupBy(c => string.IsNullOrWhiteSpace(c.Categorie) ? "Non catégorisé" : c.Categorie)
            .Select(g => new CategorieStatDTO { Categorie = g.Key, Nombre = g.Count() })
            .ToList();

    public async Task<List<UserResumeDTO>> FindUsersAsync(long competenceId, NiveauCompetence niveauMin)
    {
        await GetCompetenceAsync(competenceId);
        var users = await userCompetenceRepository.FindUsersAsync(competenceId, niveauMin.AuMoins());
        return users.Select(u => u.ToResumeDto()).ToList();
    }

    public async Task<List<CompetenceDTO>> GetRecommandeesAsync(long userId)
    {
        var acquises = await userCompetenceRepository.FindByUserAsync(userId);
        var categories = acquises.Select(uc => uc.Competence.Categorie).OfType<string>().Distinct().ToList();
        var idsAcquis = acquises.Select(uc => uc.CompetenceId).ToHashSet();
        var candidates = await competenceRepository.FindByCategoriesAsync(categories);

        return ToDtos(candidates.Where(c => !idsAcquis.Contains(c.Id)).Take(5));
    }

    public async Task<CompetenceDTO> CreateCompetenceAsync(CompetenceCreateRequest request)
    {
        var nom = request.Nom!.Trim();
        await EnsureNomDisponibleAsync(nom);

        var competence = await competenceRepository.AddAsync(new Competence
        {
            Nom = nom,
            Description = request.Description,
            Categorie = request.Categorie
        });

        await historiqueService.LogActionAsync(TypeAction.CREATE, "Competence", competence.Id,
            nouvellesValeurs: $"Création de la compétence: {competence.Nom}");

        return competence.ToDto();
    }

    public async Task<CompetenceDTO> UpdateCompetenceAsync(long id, CompetenceUpdateRequest request)
    {
        var competence = await GetCompetenceAsync(id);

        if (request.Nom is not null)
        {
            var nom = request.Nom.Trim();

            if (!nom.Equals(competence.Nom, StringComparison.OrdinalIgnoreCase))
            {
                await EnsureNomDisponibleAsync(nom);
            }

            competence.Nom = nom;
        }

        if (request.Description is not null) competence.Description = request.Description;
        if (request.Categorie is not null) competence.Categorie = request.Categorie;

        await competenceRepository.UpdateAsync(competence);
        await historiqueService.LogActionAsync(TypeAction.UPDATE, "Competence", id,
            nouvellesValeurs: $"Mise à jour de la compétence: {competence.Nom}");

        return competence.ToDto();
    }

    public async Task DeleteCompetenceAsync(long id)
    {
        var competence = await GetCompetenceAsync(id);

        if (competence.UserCompetences.Count > 0)
        {
            throw new BusinessRuleException(
                $"Impossible de supprimer une compétence utilisée par {competence.UserCompetences.Count} utilisateur(s)",
                "COMPETENCE_IN_USE");
        }

        if (await competenceRepository.IsRequiredByTacheAsync(id))
        {
            throw new BusinessRuleException(
                "Impossible de supprimer une compétence requise par une tâche", "COMPETENCE_IN_USE");
        }

        await competenceRepository.DeleteAsync(competence);
        await historiqueService.LogActionAsync(TypeAction.DELETE, "Competence", id,
            $"Suppression de la compétence: {competence.Nom}");
    }

    private async Task<Competence> GetCompetenceAsync(long id) =>
        await competenceRepository.FindByIdAsync(id) ?? throw new ResourceNotFoundException("Compétence", id);

    private async Task EnsureNomDisponibleAsync(string nom)
    {
        if (await competenceRepository.FindByNomAsync(nom) is not null)
        {
            throw new BusinessRuleException("Une compétence avec ce nom existe déjà", "DUPLICATE_NAME");
        }
    }

    private static List<CompetenceDTO> ToDtos(IEnumerable<Competence> competences) =>
        competences.Select(c => c.ToDto()).ToList();
}
