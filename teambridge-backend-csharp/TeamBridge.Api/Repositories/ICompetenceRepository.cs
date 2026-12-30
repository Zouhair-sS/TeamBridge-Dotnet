using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public interface ICompetenceRepository : IRepository<Competence>
{
    Task<Competence?> FindByNomAsync(string nom);
    Task<List<Competence>> FindAllOrderByNomAsync();
    Task<List<Competence>> FindByCategorieAsync(string categorie);
    Task<List<Competence>> FindByCategoriesAsync(IReadOnlyCollection<string> categories);
    Task<bool> IsRequiredByTacheAsync(long competenceId);
}
