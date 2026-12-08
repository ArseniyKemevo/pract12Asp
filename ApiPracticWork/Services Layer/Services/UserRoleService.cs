namespace ApiPracticWork.Services_Layer.Services;

public class UserRoleService(IRepository<UserRole> repository, IMapper mapper) : IUserRoleService
{
    public async Task<(List<UserRoleDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize, ur => ur.User, ur => ur.Role);
        return (mapper.Map<List<UserRoleDTO>>(items), total);
    }

    public async Task<UserRoleDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: true, ur => ur.User, ur => ur.Role);
        return entity is null ? null : mapper.Map<UserRoleDTO>(entity);
    }

    public async Task<UserRoleDTO> CreateAsync(CreateUserRoleDTO dto)
    {
        var entity = mapper.Map<UserRole>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        var created = await repository.GetByIdAsync(entity.Id, asNoTracking: true, ur => ur.User, ur => ur.Role);
        return mapper.Map<UserRoleDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserRoleDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchUserRoleDTO dto)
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