namespace ApiPracticWork.Services_Layer.Services;

public interface IProductReservationService
{
    Task<(List<ProductReservationDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<ProductReservationDTO?> GetByIdAsync(int id);

    Task<ProductReservationDTO> ReserveProductAsync(CreateProductReservationDTO dto);

    Task<bool> CancelReservationAsync(int id);
}