namespace ApiPracticWork.Services_Layer.Services;

public interface IProductService
{
    Task<(List<ProductDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<ProductsResponseV2DTO> GetAllV2Async(int page = 1, int pageSize = 10);
    Task<ProductDTO?> GetByIdAsync(int id);
    Task<ProductV2DTO?> GetByIdV2Async(int id);
    Task<ProductDTO> CreateAsync(CreateProductDTO dto);
    Task<bool> UpdateAsync(int id, UpdateProductDTO dto);
    Task<bool> PatchAsync(int id, PatchProductDTO dto);
    Task<bool> DeleteAsync(int id);
}