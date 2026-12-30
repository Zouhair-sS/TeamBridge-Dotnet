using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class UserRepository(AppDbContext db) : Repository<User>(db), IUserRepository
{
    public Task<User?> FindByEmailAsync(string email) =>
        Query.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> ExistsByEmailAsync(string email) =>
        Query.AnyAsync(u => u.Email == email);

    public Task<List<User>> FindByRoleAsync(Role role) =>
        FindWhereAsync(u => u.Role == role);

    public Task<List<User>> SearchByNomAsync(string nom) =>
        FindWhereAsync(u => u.Nom.Contains(nom));

    public Task<List<User>> FindAllByIdsAsync(IReadOnlyCollection<long> ids) =>
        FindWhereAsync(u => ids.Contains(u.Id));

    public Task<List<User>> FindPageAsync(int page, int size) =>
        Query.OrderBy(u => u.Nom).ThenBy(u => u.Id).Skip(page * size).Take(size).ToListAsync();

    public Task<bool> HasActiveProjetsAsync(long userId) =>
        Db.Projets.AnyAsync(p => p.ResponsableId == userId && p.Statut != StatutProjet.TERMINE);
}
