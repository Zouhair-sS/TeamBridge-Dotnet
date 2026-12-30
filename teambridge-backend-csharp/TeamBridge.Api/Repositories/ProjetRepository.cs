using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class ProjetRepository(AppDbContext db) : Repository<Projet>(db), IProjetRepository
{
    protected override IQueryable<Projet> Query => Db.Set<Projet>()
        .Include(p => p.Responsable)
        .Include(p => p.Equipe).ThenInclude(e => e!.Membres)
        .Include(p => p.Equipe).ThenInclude(e => e!.Chef)
        .Include(p => p.Participants)
        .Include(p => p.Taches);

    public Task<List<Projet>> FindByUserRelatedAsync(long userId) =>
        FindWhereAsync(p =>
            p.ResponsableId == userId
            || p.Participants.Any(u => u.Id == userId)
            || p.Equipe!.ChefId == userId
            || p.Equipe!.Membres.Any(u => u.Id == userId));

    public Task<List<Projet>> FindByStatutAsync(StatutProjet statut) =>
        FindWhereAsync(p => p.Statut == statut);

    public Task<List<Projet>> FindByResponsableAsync(long responsableId) =>
        FindWhereAsync(p => p.ResponsableId == responsableId);

    public Task<List<Projet>> FindLateAsync(DateOnly aujourdhui) =>
        FindWhereAsync(p => p.DateFinPrevue < aujourdhui && p.Statut != StatutProjet.TERMINE);
}
