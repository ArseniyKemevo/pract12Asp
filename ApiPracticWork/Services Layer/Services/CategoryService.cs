namespace ApiPracticWork.Services_Layer.Services;

public class CategoryService(IRepository<Category> repository, IMapper mapper) : ICategoryService
{
    public async Task<(List<CategoryDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        var (items, total) = await repository.GetAllPagedAsync(page, pageSize);
        return (mapper.Map<List<CategoryDTO>>(items), total);
    }

    public async Task<CategoryDTO?> GetByIdAsync(int id)
    {
        var entity = await repository.GetByIdAsync(id);
        return entity is null ? null : mapper.Map<CategoryDTO>(entity);
    }

    public async Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto)
    {
        var entity = mapper.Map<Category>(dto);
        await repository.AddAsync(entity);
        await repository.SaveChangesAsync();
        return mapper.Map<CategoryDTO>(entity);
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDTO dto)
    {
        var entity = await repository.GetByIdAsync(id, asNoTracking: false);
        if (entity is null) return false;
        mapper.Map(dto, entity);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchCategoryDTO dto)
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