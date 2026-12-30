using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class UserCompetenceRepository(AppDbContext db) : Repository<UserCompetence>(db), IUserCompetenceRepository
{
    protected override IQueryable<UserCompetence> Query => Db.Set<UserCompetence>()
        .Include(uc => uc.Competence);

    public Task<List<UserCompetence>> FindByUserAsync(long userId) =>
        FindWhereAsync(uc => uc.UserId == userId);

    public Task<UserCompetence?> FindByUserAndCompetenceAsync(long userId, long competenceId) =>
        Query.FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CompetenceId == competenceId);

    public Task<List<User>> FindUsersAsync(long competenceId, IReadOnlyCollection<NiveauCompetence> niveaux) =>
        Db.UserCompetences
            .Where(uc => uc.CompetenceId == competenceId && niveaux.Contains(uc.Niveau))
            .Select(uc => uc.User)
            .OrderBy(u => u.Nom)
            .ToListAsync();
}
