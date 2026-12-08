namespace ApiPracticWork.Services.DTO;

public record CartItemDTO(int Id, int CartId, int ProductId, ProductDTO? Product, int Quantity);
public record CreateCartItemDTO(int CartId, int ProductId, int Quantity);
public record UpdateCartItemDTO(int CartId, int ProductId, int Quantity);
public record PatchCartItemDTO(int? CartId, int? ProductId, int? Quantity);