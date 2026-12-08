namespace ApiPracticWork.Services_Layer.Services;

public class OrderService(IRepository<Order> repository, IMapper mapper) : IOrderService
{
    public async Task<(List<OrderDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize, o => o.User, o => o.OrderItems);
        return (mapper.Map<List<OrderDTO>>(items), total);
    }

    public async Task<OrderDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: true, o => o.User, o => o.OrderItems);
        return entity is null ? null : mapper.Map<OrderDTO>(entity);
    }

    public async Task<OrderDTO> CreateAsync(CreateOrderDTO dto)
    {
        var entity = mapper.Map<Order>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        var created = await repository.GetByIdAsync(entity.Id, asNoTracking: true, o => o.User, o => o.OrderItems);
        return mapper.Map<OrderDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateOrderDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchOrderDTO dto)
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

    public async Task<List<OrderDTO>> GetByUserIdAsync(int userId)
    {
        var items = await repository.FindAsync(o => o.UserId == userId, o => o.User, o => o.OrderItems);
        return mapper.Map<List<OrderDTO>>(items);
    }
}