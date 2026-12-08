namespace ApiPracticWork.Services.DTO;

public record OrderItemDTO(int Id, int OrderId, int ProductId, ProductDTO? Product, int Quantity);
public record CreateOrderItemDTO(int OrderId, int ProductId, int Quantity);
public record UpdateOrderItemDTO(int OrderId, int ProductId, int Quantity);
public record PatchOrderItemDTO(int? OrderId, int? ProductId, int? Quantity);