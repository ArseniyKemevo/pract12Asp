namespace ApiPracticWork.Services_Layer.Services;

public class CartItemService(IRepository<CartItem> repository, IMapper mapper) : ICartItemService
{
    public async Task<(List<CartItemDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize, ci => ci.Product);
        return (mapper.Map<List<CartItemDTO>>(items), total);
    }

    public async Task<CartItemDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: true, ci => ci.Product);
        return entity is null ? null : mapper.Map<CartItemDTO>(entity);
    }

    public async Task<CartItemDTO> CreateAsync(CreateCartItemDTO dto)
    {
        var entity = mapper.Map<CartItem>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        var created = await repository.GetByIdAsync(entity.Id, asNoTracking: true, ci => ci.Product);
        return mapper.Map<CartItemDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCartItemDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchCartItemDTO dto)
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