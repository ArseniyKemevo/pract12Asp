namespace ApiPracticWork.Services.DTO;

public record RoleDTO(int Id, string Name);
public record CreateRoleDTO(string Name);
public record UpdateRoleDTO(string Name);
public record PatchRoleDTO(string? Name);