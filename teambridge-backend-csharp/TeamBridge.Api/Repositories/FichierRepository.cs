using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class FichierRepository(AppDbContext db) : Repository<Fichier>(db), IFichierRepository
{
    protected override IQueryable<Fichier> Query => Db.Set<Fichier>()
        .Include(f => f.UploadPar)
        .Include(f => f.Projet)
        .Include(f => f.Tache);

    public Task<List<Fichier>> FindByProjetAsync(long projetId) =>
        FindWhereAsync(f => f.ProjetId == projetId);

    public Task<List<Fichier>> FindByTacheAsync(long tacheId) =>
        FindWhereAsync(f => f.TacheId == tacheId);

    public Task<List<Fichier>> FindByUploaderAsync(long userId) =>
        FindWhereAsync(f => f.UploadParId == userId);

    public Task<List<Fichier>> FindAllOfProjetAsync(long projetId) =>
        FindWhereAsync(f => f.ProjetId == projetId || f.Tache!.ProjetId == projetId);
}
