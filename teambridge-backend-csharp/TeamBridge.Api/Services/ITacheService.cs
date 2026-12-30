using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Services;

public interface ITacheService
{
    Task<List<TacheDTO>> FindAllAsync();
    Task<TacheDTO> FindByIdAsync(long id);
    Task<List<TacheDTO>> FindByProjetAsync(long projetId);
    Task<List<TacheDTO>> FindByAssigneAsync(long assigneId);
    Task<List<TacheDTO>> FindLateAsync();
    Task<TacheDTO> CreateTacheAsync(TacheCreateRequest request);
    Task<TacheDTO> UpdateTacheAsync(long id, TacheUpdateRequest request);
    Task<TacheDTO> ChangeStatutAsync(long id, StatutTache nouveauStatut);
    Task DeleteTacheAsync(long id);
    Task<List<UserResumeDTO>> SuggestAssigneesAsync(long tacheId);
}
