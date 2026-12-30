using TeamBridge.Api.DTOs.Requests;
using TeamBridge.Api.DTOs.Responses;

namespace TeamBridge.Api.Services;

public interface IEvenementService
{
    Task<List<EvenementDTO>> FindAllAsync();
    Task<EvenementDTO> FindByIdAsync(long id);
    Task<List<EvenementDTO>> FindProchainsAsync();
    Task<List<EvenementDTO>> FindByProjetAsync(long projetId);
    Task<List<EvenementDTO>> FindByParticipantAsync(long userId);
    Task<List<EvenementDTO>> FindBetweenAsync(DateTime debut, DateTime fin);
    Task<EvenementDTO> CreateEvenementAsync(EvenementCreateRequest request);
    Task<EvenementDTO> UpdateEvenementAsync(long id, EvenementUpdateRequest request);
    Task DeleteEvenementAsync(long id);
    Task InscrireParticipantAsync(long evenementId, long userId);
    Task DesinscrireParticipantAsync(long evenementId, long userId);
    Task<EvenementStatsDTO> GetStatsAsync();
}
