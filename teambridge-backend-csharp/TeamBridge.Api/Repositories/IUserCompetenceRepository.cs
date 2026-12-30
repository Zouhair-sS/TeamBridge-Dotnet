using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IUserCompetenceRepository : IRepository<UserCompetence>
{
    Task<List<UserCompetence>> FindByUserAsync(long userId);
    Task<UserCompetence?> FindByUserAndCompetenceAsync(long userId, long competenceId);
    Task<List<User>> FindUsersAsync(long competenceId, IReadOnlyCollection<NiveauCompetence> niveaux);
}
