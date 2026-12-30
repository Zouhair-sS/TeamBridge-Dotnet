using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface ITacheRepository : IRepository<Tache>
{
    Task<List<Tache>> FindByUserRelatedAsync(long userId);
    Task<List<Tache>> FindByProjetAsync(long projetId);
    Task<List<Tache>> FindByAssigneAsync(long assigneId);
    Task<List<Tache>> FindLateAsync(DateOnly aujourdhui);
    Task<List<Tache>> FindDueBetweenAsync(DateOnly debut, DateOnly fin);
}
