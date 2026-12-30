using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IProjetRepository : IRepository<Projet>
{
    Task<List<Projet>> FindByUserRelatedAsync(long userId);
    Task<List<Projet>> FindByStatutAsync(StatutProjet statut);
    Task<List<Projet>> FindByResponsableAsync(long responsableId);
    Task<List<Projet>> FindLateAsync(DateOnly aujourdhui);
}
