namespace ApiPracticWork.Services_Layer.Services;

public interface IOrderItemService
{
    Task<(List<OrderItemDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<OrderItemDTO?> GetByIdAsync(int id);
    Task<OrderItemDTO> CreateAsync(CreateOrderItemDTO dto);
    Task<bool> UpdateAsync(int id, UpdateOrderItemDTO dto);
    Task<bool> PatchAsync(int id, PatchOrderItemDTO dto);
    Task<bool> DeleteAsync(int id);
}