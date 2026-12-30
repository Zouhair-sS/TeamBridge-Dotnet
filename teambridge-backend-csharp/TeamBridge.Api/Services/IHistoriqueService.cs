using TeamBridge.Api.DTOs.Responses;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Services;

public interface IHistoriqueService
{
    Task LogActionAsync(TypeAction action, string entite, long entiteId, string? anciennesValeurs = null, string? nouvellesValeurs = null, long? utilisateurId = null);
    Task<List<HistoriqueActionDTO>> GetByEntiteAsync(string entite, long entiteId);
    Task<List<HistoriqueActionDTO>> GetByUtilisateurAsync(long utilisateurId);
    Task<List<HistoriqueActionDTO>> GetByActionAsync(TypeAction action);
    Task<List<HistoriqueActionDTO>> GetRecentsAsync(int limite);
    Task<List<HistoriqueActionDTO>> GetByPeriodeAsync(DateTime debut, DateTime fin);
    Task<HistoriqueStatsDTO> GetStatsAsync();
}
