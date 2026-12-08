namespace ApiPracticWork.Services.DTO;

public record UserRoleDTO(int Id, int UserId, UserDTO? User, int RoleId, RoleDTO? Role);
public record CreateUserRoleDTO(int UserId, int RoleId);
public record UpdateUserRoleDTO(int UserId, int RoleId);
public record PatchUserRoleDTO(int? UserId, int? RoleId);