using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;
using TeamBridge.Api.Entities;
using TeamBridge.Api.Entities.Enums;

namespace TeamBridge.Api.Repositories;

public class CompetenceRepository(AppDbContext db) : Repository<Competence>(db), ICompetenceRepository
{
    protected override IQueryable<Competence> Query => Db.Set<Competence>()
        .Include(c => c.UserCompetences);

    public Task<Competence?> FindByNomAsync(string nom) =>
        Query.FirstOrDefaultAsync(c => c.Nom == nom);

    public Task<List<Competence>> FindAllOrderByNomAsync() =>
        Query.OrderBy(c => c.Nom).ToListAsync();

    public Task<List<Competence>> FindByCategorieAsync(string categorie) =>
        FindWhereAsync(c => c.Categorie == categorie);

    public Task<List<Competence>> FindByCategoriesAsync(IReadOnlyCollection<string> categories) =>
        FindWhereAsync(c => categories.Contains(c.Categorie!));

    public Task<bool> IsRequiredByTacheAsync(long competenceId) =>
        Db.CompetencesRequises.AnyAsync(cr => cr.CompetenceId == competenceId);
}
