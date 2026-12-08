namespace ApiPracticWork.Services.DTO;

public record OrderDTO(int Id, int UserId, UserDTO? User, List<OrderItemDTO>? OrderItems);
public record CreateOrderDTO(int UserId);
public record UpdateOrderDTO(int UserId);
public record PatchOrderDTO(int? UserId);