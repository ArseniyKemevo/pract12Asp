namespace ApiPracticWork.Services_Layer.Services;

public interface IUserRoleService
{
    Task<(List<UserRoleDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<UserRoleDTO?> GetByIdAsync(int id);
    Task<UserRoleDTO> CreateAsync(CreateUserRoleDTO dto);
    Task<bool> UpdateAsync(int id, UpdateUserRoleDTO dto);
    Task<bool> PatchAsync(int id, PatchUserRoleDTO dto);
    Task<bool> DeleteAsync(int id);
}