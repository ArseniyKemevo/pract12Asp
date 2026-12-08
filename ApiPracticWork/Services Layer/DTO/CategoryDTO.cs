namespace ApiPracticWork.Services.DTO;

public record CategoryDTO(int Id, string Name);
public record CreateCategoryDTO(string Name);
public record UpdateCategoryDTO(string Name);
public record PatchCategoryDTO(string? Name);