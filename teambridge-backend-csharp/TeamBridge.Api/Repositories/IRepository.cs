namespace TeamBridge.Api.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> FindByIdAsync(long id);
    Task<List<T>> FindAllAsync();
    Task<int> CountAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
