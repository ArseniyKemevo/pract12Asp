namespace ApiPracticWork.Services_Layer.Services;

public class CartService(IRepository<Cart> repository, IMapper mapper) : ICartService
{
    public async Task<(List<CartDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize, c => c.User, c => c.CartItems);
        return (mapper.Map<List<CartDTO>>(items), total);
    }

    public async Task<CartDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: true, c => c.User, c => c.CartItems);
        return entity is null ? null : mapper.Map<CartDTO>(entity);
    }

    public async Task<CartDTO> CreateAsync(CreateCartDTO dto)
    {
        var entity = mapper.Map<Cart>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        var created = await repository.GetByIdAsync(entity.Id, asNoTracking: true, c => c.User, c => c.CartItems);
        return mapper.Map<CartDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCartDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchCartDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        repository.Remove(entity);
        await repository.SaveChangesAsync();
        return true;
    }
}