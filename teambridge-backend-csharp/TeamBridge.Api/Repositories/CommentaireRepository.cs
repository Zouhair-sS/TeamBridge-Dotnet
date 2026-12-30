using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class CommentaireRepository(AppDbContext db) : Repository<Commentaire>(db), ICommentaireRepository
{
    protected override IQueryable<Commentaire> Query => Db.Set<Commentaire>()
        .Include(c => c.Auteur);

    public async Task<List<Commentaire>> FindRacinesByTacheAsync(long tacheId)
    {
        var commentaires = await Query
            .Where(c => c.TacheId == tacheId)
            .OrderBy(c => c.DateCreation)
            .ToListAsync();

        return commentaires.Where(c => c.ParentId == null).ToList();
    }
}
