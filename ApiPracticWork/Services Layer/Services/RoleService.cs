namespace ApiPracticWork.Services_Layer.Services;

public class RoleService(IRepository<Role> repository, IMapper mapper) : IRoleService
{
    public async Task<(List<RoleDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize);
        return (mapper.Map<List<RoleDTO>>(items), total);
    }

    public async Task<RoleDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        return entity is null ? null : mapper.Map<RoleDTO>(entity);
    }

    public async Task<RoleDTO> CreateAsync(CreateRoleDTO dto)
    {
        var entity = mapper.Map<Role>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        return mapper.Map<RoleDTO>(entity);
    }

    public async Task<bool> UpdateAsync(int id, UpdateRoleDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchRoleDTO dto)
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