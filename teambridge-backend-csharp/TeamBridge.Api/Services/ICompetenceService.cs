using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Services;

public interface ICompetenceService
{
    Task<List<CompetenceDTO>> FindAllAsync();
    Task<CompetenceDTO> FindByIdAsync(long id);
    Task<CompetenceDTO> FindByNomAsync(string nom);
    Task<List<CompetenceDTO>> FindByCategorieAsync(string categorie);
    Task<List<CompetenceDTO>> GetDisponiblesAsync();
    Task<List<CategorieStatDTO>> GetStatsByCategorieAsync();
    Task<List<UserResumeDTO>> FindUsersAsync(long competenceId, NiveauCompetence niveauMin);
    Task<List<CompetenceDTO>> GetRecommandeesAsync(long userId);
    Task<CompetenceDTO> CreateCompetenceAsync(CompetenceCreateRequest request);
    Task<CompetenceDTO> UpdateCompetenceAsync(long id, CompetenceUpdateRequest request);
    Task DeleteCompetenceAsync(long id);
}
