using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Services;

public interface IUserService
{
    Task<List<UserDTO>> FindAllAsync();
    Task<PageDTO<UserDTO>> FindPageAsync(int page, int size);
    Task<UserDTO> FindByIdAsync(long id);
    Task<UserDTO> FindByEmailAsync(string email);
    Task<List<UserDTO>> FindByRoleAsync(Role role);
    Task<List<UserDTO>> SearchByNomAsync(string nom);
    Task<UserDTO> CreateUserAsync(UserCreateRequest request);
    Task<UserDTO> UpdateUserAsync(long id, UserUpdateRequest request);
    Task DeleteUserAsync(long id);
    Task<List<UserCompetenceDTO>> GetCompetencesAsync(long userId);
    Task AddCompetenceAsync(long userId, long competenceId, int niveau, int? anneesExperience);
    Task RemoveCompetenceAsync(long userId, long competenceId);
    Task<List<ProjetDTO>> GetProjetsAsync(long userId);
    Task<List<ProjetDTO>> GetProjetsResponsableAsync(long userId);
    Task<List<EquipeDTO>> GetEquipesAsync(long userId);
}
