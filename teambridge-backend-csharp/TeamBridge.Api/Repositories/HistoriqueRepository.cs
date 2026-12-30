using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class HistoriqueRepository(AppDbContext db) : Repository<HistoriqueAction>(db), IHistoriqueRepository
{
    protected override IQueryable<HistoriqueAction> Query => Db.Set<HistoriqueAction>()
        .Include(h => h.Utilisateur);

    public Task<List<HistoriqueAction>> FindByEntiteAsync(string entite, long entiteId) =>
        Query.Where(h => h.Entite == entite && h.EntiteId == entiteId).OrderByDescending(h => h.DateAction).ToListAsync();

    public Task<List<HistoriqueAction>> FindByUtilisateurAsync(long utilisateurId) =>
        Query.Where(h => h.UtilisateurId == utilisateurId).OrderByDescending(h => h.DateAction).ToListAsync();

    public Task<List<HistoriqueAction>> FindByActionAsync(string action) =>
        Query.Where(h => h.Action == action).OrderByDescending(h => h.DateAction).ToListAsync();

    public Task<List<HistoriqueAction>> FindRecentsAsync(int limite) =>
        Query.OrderByDescending(h => h.DateAction).Take(limite).ToListAsync();

    public Task<List<HistoriqueAction>> FindBetweenAsync(DateTime debut, DateTime fin) =>
        Query.Where(h => h.DateAction >= debut && h.DateAction <= fin).OrderByDescending(h => h.DateAction).ToListAsync();
}
