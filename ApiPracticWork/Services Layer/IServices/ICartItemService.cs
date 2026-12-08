namespace ApiPracticWork.Services_Layer.Services;

public interface ICartItemService
{
    Task<(List<CartItemDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<CartItemDTO?> GetByIdAsync(int id);
    Task<CartItemDTO> CreateAsync(CreateCartItemDTO dto);
    Task<bool> UpdateAsync(int id, UpdateCartItemDTO dto);
    Task<bool> PatchAsync(int id, PatchCartItemDTO dto);
    Task<bool> DeleteAsync(int id);
}