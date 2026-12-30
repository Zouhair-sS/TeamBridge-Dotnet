using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IEquipeRepository : IRepository<Equipe>
{
    Task<bool> ExistsByNomAsync(string nom);
    Task<List<Equipe>> FindByUserRelatedAsync(long userId);
    Task<List<Equipe>> FindByChefAsync(long chefId);
    Task<List<Equipe>> FindByMembreAsync(long userId);
    Task<List<Equipe>> FindSansChefAsync();
    Task<Equipe?> FindByIdWithStatsAsync(long id);
}
