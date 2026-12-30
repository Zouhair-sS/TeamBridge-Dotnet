using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TeamBridge.Api.Data;

namespace TeamBridge.Api.Repositories;

public abstract class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    protected AppDbContext Db { get; } = db;

    protected virtual IQueryable<T> Query => Db.Set<T>();

    public virtual Task<T?> FindByIdAsync(long id) =>
        Query.FirstOrDefaultAsync(e => EF.Property<long>(e, "Id") == id);

    public virtual Task<List<T>> FindAllAsync() =>
        Query.OrderBy(e => EF.Property<long>(e, "Id")).ToListAsync();

    public Task<int> CountAsync() => Db.Set<T>().CountAsync();

    public async Task<T> AddAsync(T entity)
    {
        Db.Add(entity);
        await Db.SaveChangesAsync();
        return entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        if (Db.Entry(entity).State == EntityState.Detached)
        {
            Db.Update(entity);
        }

        await Db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(T entity)
    {
        Db.Remove(entity);
        await Db.SaveChangesAsync();
    }

    protected Task<List<T>> FindWhereAsync(Expression<Func<T, bool>> condition) =>
        Query.Where(condition).OrderBy(e => EF.Property<long>(e, "Id")).ToListAsync();
}
