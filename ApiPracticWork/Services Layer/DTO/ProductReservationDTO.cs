namespace ApiPracticWork.Services.DTO;

public record ProductReservationDTO(
    int Id,
    int UserId,
    UserDTO? User,
    int ProductId,
    ProductDTO? Product,
    int Quantity,
    DateTime ReservedAt,
    DateTime? CancelledAt,
    bool IsActive);

public record CreateProductReservationDTO(int UserId, int ProductId, int Quantity);