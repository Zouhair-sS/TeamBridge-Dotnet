using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;

namespace TeamBridge.Api.Services;

public interface IEquipeService
{
    Task<List<EquipeDTO>> FindAllAsync();
    Task<EquipeDTO> FindByIdAsync(long id);
    Task<List<EquipeDTO>> FindByChefAsync(long chefId);
    Task<List<EquipeDTO>> FindByMembreAsync(long userId);
    Task<List<EquipeDTO>> FindSansChefAsync();
    Task<EquipeDTO> CreateEquipeAsync(EquipeCreateRequest request);
    Task<EquipeDTO> UpdateEquipeAsync(long id, EquipeUpdateRequest request);
    Task DeleteEquipeAsync(long id);
    Task<List<UserResumeDTO>> GetMembresAsync(long equipeId);
    Task AddMembreAsync(long equipeId, long userId);
    Task RemoveMembreAsync(long equipeId, long userId);
    Task SetChefAsync(long equipeId, long userId);
    Task<EquipeStatsDTO> GetStatsAsync(long equipeId);
}
