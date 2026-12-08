namespace ApiPracticWork.Repositories_Layer;

public class Repository<T>(AppDbContext context) : IRepository<T> where T : class
{
    protected readonly AppDbContext Context = context;
    protected readonly DbSet<T> DbSet = context.Set<T>();

    public async Task<(List<T> Items, int TotalCount)> GetAllPagedAsync(
        int page,
        int pageSize,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = DbSet.AsNoTracking();

        foreach (var include in includes)
            query = query.Include(include);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(e => EF.Property<int>(e, "Id"))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<T?> GetByIdAsync(
        int id,
        bool asNoTracking = true,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = asNoTracking ? DbSet.AsNoTracking() : DbSet;

        foreach (var include in includes)
            query = query.Include(include);

        return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);
    }

    public async Task<T?> FirstOrDefaultAsync(
        Expression<Func<T, bool>> predicate,
        bool asNoTracking = false,
        params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = asNoTracking ? DbSet.AsNoTracking() : DbSet;

        foreach (var include in includes)
            query = query.Include(include);

        return await query.FirstOrDefaultAsync(predicate);
    }

    public async Task<List<T>> FindAsync(
    Expression<Func<T, bool>> predicate,
    params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = DbSet.AsNoTracking().Where(predicate);

        foreach (var include in includes)
            query = query.Include(include);

        return await query.OrderBy(e => EF.Property<int>(e, "Id")).ToListAsync();
    }

    public async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

    public void Remove(T entity) => DbSet.Remove(entity);

    public async Task<int> SaveChangesAsync() => await Context.SaveChangesAsync();
}