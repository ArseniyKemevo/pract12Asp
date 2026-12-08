namespace ApiPracticWork.Services_Layer.Services;

public class ProductReservationService(
    IRepository<ProductReservation> reservationRepository,
    IRepository<Product> productRepository,
    IRepository<User> userRepository,
    IMapper mapper) : IProductReservationService
{
    public async Task<(List<ProductReservationDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var (items, totalCount) = await reservationRepository.GetAllPagedAsync(
            page, pageSize, r => r.User, r => r.Product);

        return (mapper.Map<List<ProductReservationDTO>>(items), totalCount);
    }

    public async Task<ProductReservationDTO?> GetByIdAsync(int id)
    {
        var reservation = await reservationRepository.GetByIdAsync(
            id, asNoTracking: true, r => r.User, r => r.Product);

        return reservation is null ? null : mapper.Map<ProductReservationDTO>(reservation);
    }

    public async Task<ProductReservationDTO> ReserveProductAsync(CreateProductReservationDTO dto)
    {
        if (dto.Quantity <= 0)
            throw new InvalidOperationException("Количество для резервирования должно быть больше нуля.");

        var user = await userRepository.GetByIdAsync(dto.UserId, asNoTracking: true)
            ?? throw new KeyNotFoundException($"Пользователь с Id={dto.UserId} не найден.");

        var product = await productRepository.GetByIdAsync(dto.ProductId, asNoTracking: false, p => p.Category)
            ?? throw new KeyNotFoundException($"Товар с Id={dto.ProductId} не найден.");

        if (product.StockQuantity < dto.Quantity)
            throw new InvalidOperationException(
                $"Недостаточно товара '{product.Name}' на складе. Доступно: {product.StockQuantity}, запрошено: {dto.Quantity}.");

        product.StockQuantity -= dto.Quantity;

        var reservation = mapper.Map<ProductReservation>(dto);
        await reservationRepository.AddAsync(reservation);

        await reservationRepository.SaveChangesAsync();

        reservation.User = user;
        reservation.Product = product;
        return mapper.Map<ProductReservationDTO>(reservation);
    }

    public async Task<bool> CancelReservationAsync(int id)
    {
        var reservation = await reservationRepository.FirstOrDefaultAsync(
            r => r.Id == id && r.IsActive,
            asNoTracking: false,
            r => r.Product);

        if (reservation is null)
            return false;

        reservation.Product.StockQuantity += reservation.Quantity;

        reservation.IsActive = false;
        reservation.CancelledAt = DateTime.UtcNow;

        await reservationRepository.SaveChangesAsync();
        return true;
    }
}