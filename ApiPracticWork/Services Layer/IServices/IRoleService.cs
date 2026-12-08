namespace ApiPracticWork.Services_Layer.Services;

public interface IRoleService
{
    Task<(List<RoleDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<RoleDTO?> GetByIdAsync(int id);
    Task<RoleDTO> CreateAsync(CreateRoleDTO dto);
    Task<bool> UpdateAsync(int id, UpdateRoleDTO dto);
    Task<bool> PatchAsync(int id, PatchRoleDTO dto);
    Task<bool> DeleteAsync(int id);
}