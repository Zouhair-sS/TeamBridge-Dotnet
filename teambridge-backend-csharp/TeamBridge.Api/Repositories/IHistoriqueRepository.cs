using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IHistoriqueRepository : IRepository<HistoriqueAction>
{
    Task<List<HistoriqueAction>> FindByEntiteAsync(string entite, long entiteId);
    Task<List<HistoriqueAction>> FindByUtilisateurAsync(long utilisateurId);
    Task<List<HistoriqueAction>> FindByActionAsync(string action);
    Task<List<HistoriqueAction>> FindRecentsAsync(int limite);
    Task<List<HistoriqueAction>> FindBetweenAsync(DateTime debut, DateTime fin);
}
