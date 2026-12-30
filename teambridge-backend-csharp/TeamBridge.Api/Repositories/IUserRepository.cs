using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> FindByEmailAsync(string email);
    Task<bool> ExistsByEmailAsync(string email);
    Task<List<User>> FindByRoleAsync(Role role);
    Task<List<User>> SearchByNomAsync(string nom);
    Task<List<User>> FindAllByIdsAsync(IReadOnlyCollection<long> ids);
    Task<List<User>> FindPageAsync(int page, int size);
    Task<bool> HasActiveProjetsAsync(long userId);
}
