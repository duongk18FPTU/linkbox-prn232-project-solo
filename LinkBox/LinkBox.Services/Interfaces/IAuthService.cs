using LinkBox.BusinessObjects.DTOs.Auth;

namespace LinkBox.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto);
    Task<bool> RegisterAsync(RegisterRequestDto registerDto);
}
