using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IFichierRepository : IRepository<Fichier>
{
    Task<List<Fichier>> FindByProjetAsync(long projetId);
    Task<List<Fichier>> FindByTacheAsync(long tacheId);
    Task<List<Fichier>> FindByUploaderAsync(long userId);
    Task<List<Fichier>> FindAllOfProjetAsync(long projetId);
}
