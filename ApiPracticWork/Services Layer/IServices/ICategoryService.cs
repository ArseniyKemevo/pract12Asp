namespace ApiPracticWork.Services_Layer.Services;

public interface ICategoryService
{
    Task<(List<CategoryDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<CategoryDTO?> GetByIdAsync(int id);
    Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto);
    Task<bool> UpdateAsync(int id, UpdateCategoryDTO dto);
    Task<bool> PatchAsync(int id, PatchCategoryDTO dto);
    Task<bool> DeleteAsync(int id);
}