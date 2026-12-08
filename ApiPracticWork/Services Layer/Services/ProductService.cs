using System.Globalization;

namespace ApiPracticWork.Services_Layer.Services;

public class ProductService(IRepository<Product> repository, IMapper mapper) : IProductService
{
    private static readonly CultureInfo RuCulture = CultureInfo.GetCultureInfo("ru-RU");

    public async Task<(List<ProductDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var (items, totalCount) = await repository.GetAllPagedAsync(page, pageSize, p => p.Category);
        return (mapper.Map<List<ProductDTO>>(items), totalCount);
    }

    public async Task<ProductsResponseV2DTO> GetAllV2Async(int page = 1, int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var (items, totalCount) = await repository.GetAllPagedAsync(page, pageSize, p => p.Category);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new ProductsResponseV2DTO(
            Pagination: new PaginationV2DTO(page, pageSize, totalCount, totalPages),
            Items: items.Select(MapToV2).ToList()
        );
    }

    public async Task<ProductDTO?> GetByIdAsync(int id)
    {
        var product = await repository.GetByIdAsync(id, asNoTracking: true, p => p.Category);
        return product is null ? null : mapper.Map<ProductDTO>(product);
    }

    public async Task<ProductV2DTO?> GetByIdV2Async(int id)
    {
        var product = await repository.GetByIdAsync(id, asNoTracking: true, p => p.Category);
        return product is null ? null : MapToV2(product);
    }

    private ProductV2DTO MapToV2(Product product)
    {
        var availabilityStatus = product.StockQuantity switch
        {
            <= 0 => "OutOfStock",
            <= 5 => "LowStock",
            _ => "InStock"
        };

        return new ProductV2DTO(
            Product: new ProductInfoV2DTO(
                Id: product.Id,
                Name: product.Name,
                ImageUrl: product.ImagePath,
                Category: product.Category is null ? null : mapper.Map<CategoryDTO>(product.Category)
            ),
            Pricing: new ProductPricingV2DTO(
                Amount: product.Price,
                Currency: "RUB",
                Formatted: $"{product.Price.ToString("N2", RuCulture)} ₽"
            ),
            Inventory: new ProductInventoryV2DTO(
                InStock: product.StockQuantity > 0,
                Quantity: product.StockQuantity,
                AvailabilityStatus: availabilityStatus
            ),
            Metadata: new ProductMetadataV2DTO(
                CreatedAtUtc: product.CreatedAt,
                ApiVersion: "2.0"
            )
        );
    }

    public async Task<ProductDTO> CreateAsync(CreateProductDTO dto)
    {
        var product = mapper.Map<Product>(dto);
        await repository.AddAsync(product);
        await repository.SaveChangesAsync();

        var created = await repository.GetByIdAsync(product.Id, asNoTracking: true, p => p.Category);
        return mapper.Map<ProductDTO>(created!);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDTO dto)
    {
        var product = await repository.GetByIdAsync(id, asNoTracking: false);
        if (product is null) return false;

        mapper.Map(dto, product);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchAsync(int id, PatchProductDTO dto)
    {
        var product = await repository.GetByIdAsync(id, asNoTracking: false);
        if (product is null) return false;

        mapper.Map(dto, product);
        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await repository.GetByIdAsync(id, asNoTracking: false);
        if (product is null) return false;

        repository.Remove(product);
        await repository.SaveChangesAsync();
        return true;
    }
}