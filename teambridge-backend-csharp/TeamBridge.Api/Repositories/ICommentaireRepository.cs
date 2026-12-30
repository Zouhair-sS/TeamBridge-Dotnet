using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface ICommentaireRepository : IRepository<Commentaire>
{
    Task<List<Commentaire>> FindRacinesByTacheAsync(long tacheId);
}
