namespace ApiPracticWork.Services.DTO;

public record ProductDTO(
    int Id,
    string Name,
    decimal Price,
    int StockQuantity,
    int CategoryId,
    CategoryDTO? Category,
    string? ImagePath,
    DateTime CreatedAt
);

public record CreateProductDTO(string Name, decimal Price, int StockQuantity, int CategoryId, string? ImagePath);
public record UpdateProductDTO(string Name, decimal Price, int StockQuantity, int CategoryId, string? ImagePath);
public record PatchProductDTO(string? Name, decimal? Price, int? StockQuantity, int? CategoryId, string? ImagePath);

public record ProductInfoV2DTO(
    int Id,
    string Name,
    string? ImageUrl,
    CategoryDTO? Category
);

public record ProductPricingV2DTO(
    decimal Amount,
    string Currency,
    string Formatted
);

public record ProductInventoryV2DTO(
    bool InStock,
    int Quantity,
    string AvailabilityStatus
);

public record ProductMetadataV2DTO(
    DateTime CreatedAtUtc,
    string ApiVersion
);

public record ProductV2DTO(
    ProductInfoV2DTO Product,
    ProductPricingV2DTO Pricing,
    ProductInventoryV2DTO Inventory,
    ProductMetadataV2DTO Metadata
);

public record PaginationV2DTO(
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages
);

public record ProductsResponseV2DTO(
    PaginationV2DTO Pagination,
    List<ProductV2DTO> Items
);