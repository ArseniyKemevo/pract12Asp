namespace ApiPracticWork.Services.DTO;

public record UserDTO(int Id, string Username, string Role, bool IsActive);
public record CreateUserDTO(string Username, string Password, string Role = "Customer", bool IsActive = true);
public record UpdateUserDTO(string Username, string? Password, string Role, bool IsActive);
public record PatchUserDTO(string? Username, string? Password, string? Role, bool? IsActive);