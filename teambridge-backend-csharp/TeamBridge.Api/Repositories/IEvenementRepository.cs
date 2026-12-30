using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IEvenementRepository : IRepository<Evenement>
{
    Task<List<Evenement>> FindProchainsAsync(DateTime maintenant);
    Task<int> CountProchainsAsync(DateTime maintenant);
    Task<List<Evenement>> FindByProjetAsync(long projetId);
    Task<List<Evenement>> FindByParticipantAsync(long userId);
    Task<List<Evenement>> FindBetweenAsync(DateTime debut, DateTime fin);
}
