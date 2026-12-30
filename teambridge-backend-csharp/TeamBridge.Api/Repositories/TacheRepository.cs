using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class TacheRepository(AppDbContext db) : Repository<Tache>(db), ITacheRepository
{
    protected override IQueryable<Tache> Query => Db.Set<Tache>()
        .Include(t => t.Projet)
        .Include(t => t.Assigne)
        .Include(t => t.Commentaires).ThenInclude(c => c.Auteur)
        .Include(t => t.Fichiers)
        .Include(t => t.CompetencesRequises).ThenInclude(c => c.Competence);

    public Task<List<Tache>> FindByUserRelatedAsync(long userId) =>
        FindWhereAsync(t =>
            t.Projet.ResponsableId == userId
            || t.Projet.Participants.Any(u => u.Id == userId)
            || t.Projet.Equipe!.ChefId == userId
            || t.Projet.Equipe!.Membres.Any(u => u.Id == userId));

    public Task<List<Tache>> FindByProjetAsync(long projetId) =>
        FindWhereAsync(t => t.ProjetId == projetId);

    public Task<List<Tache>> FindByAssigneAsync(long assigneId) =>
        FindWhereAsync(t => t.AssigneId == assigneId);

    public Task<List<Tache>> FindLateAsync(DateOnly aujourdhui) =>
        FindWhereAsync(t => t.DateEcheance < aujourdhui && t.Statut != StatutTache.TERMINEE);

    public Task<List<Tache>> FindDueBetweenAsync(DateOnly debut, DateOnly fin) =>
        FindWhereAsync(t =>
            t.DateEcheance >= debut
            && t.DateEcheance <= fin
            && t.AssigneId != null
            && t.Statut != StatutTache.TERMINEE);
}
