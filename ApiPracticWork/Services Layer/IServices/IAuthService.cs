using ApiPracticWork.Services_Layer.DTO;

namespace ApiPracticWork.Services_Layer.Services;

public interface IAuthService
{
    Task<AuthResultDTO> RegisterAsync(RegisterDTO dto);
    Task<AuthResultDTO> LoginAsync(LoginDTO dto);
}