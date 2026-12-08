using Microsoft.AspNetCore.Identity;

namespace ApiPracticWork.Services_Layer.Services;

public class UserService(
    IRepository<User> repository,
    IMapper mapper,
    IPasswordHasher<User> passwordHasher) : IUserService
{
    public async Task<(List<UserDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize);
        return (mapper.Map<List<UserDTO>>(items), total);
    }

    public async Task<UserDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        return entity is null ? null : mapper.Map<UserDTO>(entity);
    }

    public async Task<UserDTO> CreateAsync(CreateUserDTO dto)
    {
        var entity = mapper.Map<User>(dto);
        entity.PasswordHash = passwordHasher.HashPassword(entity, dto.Password);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        return mapper.Map<UserDTO>(entity);
    }

    public async Task<bool> UpdateAsync(int id, UpdateUserDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        if (!string.IsNullOrWhiteSpace(dto.Password))
            entity.PasswordHash = passwordHasher.HashPassword(entity, dto.Password);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchUserDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        if (!string.IsNullOrWhiteSpace(dto.Password))
            entity.PasswordHash = passwordHasher.HashPassword(entity, dto.Password);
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