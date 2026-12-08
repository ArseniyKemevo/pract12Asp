namespace ApiPracticWork.Services_Layer.Services;

public interface IOrderService
{
    Task<(List<OrderDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<OrderDTO?> GetByIdAsync(int id);
    Task<OrderDTO> CreateAsync(CreateOrderDTO dto);
    Task<bool> UpdateAsync(int id, UpdateOrderDTO dto);
    Task<bool> PatchAsync(int id, PatchOrderDTO dto);
    Task<bool> DeleteAsync(int id);

    Task<List<OrderDTO>> GetByUserIdAsync(int userId);
}