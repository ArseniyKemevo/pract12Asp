using ApiPracticWork.Services_Layer.DTO;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiPracticWork.Services_Layer.Services;

public class AuthService(
    IRepository<User> userRepository,
    IPasswordHasher<User> passwordHasher,
    IConfiguration configuration) : IAuthService
{
    public async Task<AuthResultDTO> RegisterAsync(RegisterDTO dto)
    {
        var username = dto.Username.Trim();
        var existing = await userRepository.FirstOrDefaultAsync(u => u.Username == username, asNoTracking: true);
        if (existing is not null)
            return new AuthResultDTO(false, StatusCodes.Status409Conflict, "Пользователь с таким логином уже существует.", null);

        var user = new User
        {
            Username = username,
            Role = "Customer",
            IsActive = true
        };
        user.PasswordHash = passwordHasher.HashPassword(user, dto.Password);

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        return new AuthResultDTO(true, StatusCodes.Status200OK, null, new AuthResponseDTO(token, user.Id, user.Username, user.Role));
    }

    public async Task<AuthResultDTO> LoginAsync(LoginDTO dto)
    {
        var username = dto.Username.Trim();
        var user = await userRepository.FirstOrDefaultAsync(u => u.Username == username, asNoTracking: true);
        if (user is null)
            return new AuthResultDTO(false, StatusCodes.Status401Unauthorized, "Неверный логин или пароль.", null);

        var verifyResult = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verifyResult == PasswordVerificationResult.Failed)
            return new AuthResultDTO(false, StatusCodes.Status401Unauthorized, "Неверный логин или пароль.", null);

        if (!user.IsActive)
            return new AuthResultDTO(false, StatusCodes.Status403Forbidden, "Учётная запись заблокирована.", null);

        var token = GenerateJwtToken(user);
        return new AuthResultDTO(true, StatusCodes.Status200OK, null, new AuthResponseDTO(token, user.Id, user.Username, user.Role));
    }

    private string GenerateJwtToken(User user)
    {
        var jwt = configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var expires = DateTime.UtcNow.AddMinutes(jwt.GetValue<int>("ExpiresMinutes", 60));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}