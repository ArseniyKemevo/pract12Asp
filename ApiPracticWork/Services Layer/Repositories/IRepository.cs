namespace ApiPracticWork.Repositories_Layer;

public interface IRepository<T> where T : class
{
    Task<(List<T> Items, int TotalCount)> GetAllPagedAsync(
        int page,
        int pageSize,
        params Expression<Func<T, object>>[] includes);

    Task<T?> GetByIdAsync(
        int id,
        bool asNoTracking = true,
        params Expression<Func<T, object>>[] includes);

    Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        bool asNoTracking = false,
        params Expression<Func<T, object>>[] includes);

    Task<List<T>> FindAsync(
        Expression<Func<T, bool>> predicate,
        params Expression<Func<T, object>>[] includes);

    Task AddAsync(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}