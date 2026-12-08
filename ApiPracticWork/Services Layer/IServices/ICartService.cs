namespace ApiPracticWork.Services_Layer.Services;

public interface ICartService
{
    Task<(List<CartDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<CartDTO?> GetByIdAsync(int id);
    Task<CartDTO> CreateAsync(CreateCartDTO dto);
    Task<bool> UpdateAsync(int id, UpdateCartDTO dto);
    Task<bool> PatchAsync(int id, PatchCartDTO dto);
    Task<bool> DeleteAsync(int id);
}