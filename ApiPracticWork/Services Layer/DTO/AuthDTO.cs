using System.ComponentModel.DataAnnotations;

namespace ApiPracticWork.Services_Layer.DTO;

public record RegisterDTO(
    [Required, MinLength(3)] string Username,
    [Required, MinLength(6)] string Password);

public record LoginDTO(
    [Required] string Username,
    [Required] string Password);

public record AuthResponseDTO(
    string AccessToken,
    int UserId,
    string Username,
    string Role);

public record AuthResultDTO(
    bool Success,
    int StatusCode,
    string? Error,
    AuthResponseDTO? Data);