using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class EvenementRepository(AppDbContext db) : Repository<Evenement>(db), IEvenementRepository
{
    protected override IQueryable<Evenement> Query => Db.Set<Evenement>()
        .Include(e => e.Projet)
        .Include(e => e.Participants);

    public Task<List<Evenement>> FindProchainsAsync(DateTime maintenant) =>
        Query.Where(e => e.DateDebut > maintenant).OrderBy(e => e.DateDebut).ToListAsync();

    public Task<int> CountProchainsAsync(DateTime maintenant) =>
        Db.Evenements.CountAsync(e => e.DateDebut > maintenant);

    public Task<List<Evenement>> FindByProjetAsync(long projetId) =>
        FindWhereAsync(e => e.ProjetId == projetId);

    public Task<List<Evenement>> FindByParticipantAsync(long userId) =>
        FindWhereAsync(e => e.Participants.Any(p => p.Id == userId));

    public Task<List<Evenement>> FindBetweenAsync(DateTime debut, DateTime fin) =>
        FindWhereAsync(e => e.DateDebut >= debut && e.DateDebut <= fin);
}
