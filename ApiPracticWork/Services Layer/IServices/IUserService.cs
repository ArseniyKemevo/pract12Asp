namespace ApiPracticWork.Services_Layer.Services;

public interface IUserService
{
    Task<(List<UserDTO> Items, int TotalCount)> GetAllAsync(int page = 1, int pageSize = 10);
    Task<UserDTO?> GetByIdAsync(int id);
    Task<UserDTO> CreateAsync(CreateUserDTO dto);
    Task<bool> UpdateAsync(int id, UpdateUserDTO dto);
    Task<bool> PatchAsync(int id, PatchUserDTO dto);
    Task<bool> DeleteAsync(int id);
}