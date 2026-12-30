using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class EquipeRepository(AppDbContext db) : Repository<Equipe>(db), IEquipeRepository
{
    protected override IQueryable<Equipe> Query => Db.Set<Equipe>()
        .Include(e => e.Chef)
        .Include(e => e.Membres)
        .Include(e => e.Projets);

    public Task<bool> ExistsByNomAsync(string nom) =>
        Db.Equipes.AnyAsync(e => e.Nom == nom);

    public Task<List<Equipe>> FindByUserRelatedAsync(long userId) =>
        FindWhereAsync(e => e.ChefId == userId || e.Membres.Any(m => m.Id == userId));

    public Task<List<Equipe>> FindByChefAsync(long chefId) =>
        FindWhereAsync(e => e.ChefId == chefId);

    public Task<List<Equipe>> FindByMembreAsync(long userId) =>
        FindWhereAsync(e => e.Membres.Any(m => m.Id == userId));

    public Task<List<Equipe>> FindSansChefAsync() =>
        FindWhereAsync(e => e.ChefId == null);

    public Task<Equipe?> FindByIdWithStatsAsync(long id) =>
        Query
            .Include(e => e.Projets).ThenInclude(p => p.Taches)
            .Include(e => e.Membres).ThenInclude(m => m.UserCompetences).ThenInclude(uc => uc.Competence)
            .FirstOrDefaultAsync(e => e.Id == id);
}
