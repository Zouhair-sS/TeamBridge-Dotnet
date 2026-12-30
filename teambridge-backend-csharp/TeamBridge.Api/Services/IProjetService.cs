using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Services;

public interface IProjetService
{
    Task<List<ProjetDTO>> FindAllAsync();
    Task<ProjetDTO> FindByIdAsync(long id);
    Task<List<ProjetDTO>> FindByStatutAsync(StatutProjet statut);
    Task<List<ProjetDTO>> FindByResponsableAsync(long responsableId);
    Task<List<ProjetDTO>> FindLateAsync();
    Task<ProjetDTO> CreateProjetAsync(ProjetCreateRequest request);
    Task<ProjetDTO> UpdateProjetAsync(long id, ProjetUpdateRequest request);
    Task DeleteProjetAsync(long id);
    Task AddParticipantAsync(long projetId, long userId);
    Task RemoveParticipantAsync(long projetId, long userId);
    Task<BudgetSuiviDTO> GetBudgetSuiviAsync(long projetId);
    Task<DashboardStatsDTO> GetDashboardStatsAsync();
    Task<List<UserResumeDTO>> GetMembresAsync(long projetId);
}
