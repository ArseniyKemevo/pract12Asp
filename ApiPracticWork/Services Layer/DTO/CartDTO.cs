namespace ApiPracticWork.Services.DTO;

public record CartDTO(int Id, int UserId, UserDTO? User, List<CartItemDTO>? CartItems);
public record CreateCartDTO(int UserId);
public record UpdateCartDTO(int UserId);
public record PatchCartDTO(int? UserId);