namespace ApiPracticWork.Services_Layer.Services;

public class OrderItemService(IRepository<OrderItem> repository, IMapper mapper) : IOrderItemService
{
    public async Task<(List<OrderItemDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize, oi => oi.Product);
        return (mapper.Map<List<OrderItemDTO>>(items), total);
    }

    public async Task<OrderItemDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: true, oi => oi.Product);
        return entity is null ? null : mapper.Map<OrderItemDTO>(entity);
    }

    public async Task<OrderItemDTO> CreateAsync(CreateOrderItemDTO dto)
    {
        var entity = mapper.Map<OrderItem>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        var created = await repository.GetByIdAsync(entity.Id, asNoTracking: true, oi => oi.Product);
        return mapper.Map<OrderItemDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderItemDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchOrderItemDTO dto)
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