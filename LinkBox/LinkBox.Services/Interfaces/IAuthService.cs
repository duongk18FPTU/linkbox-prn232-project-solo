using LinkBox.BusinessObjects.DTOs.Auth;

namespace LinkBox.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto);
    Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterRequestDto registerDto);
    Task<UserProfileDto?> GetProfileAsync(int userId);
    Task<AuthResponseDto> GoogleLoginAsync(
        GoogleLoginDto dto,
        CancellationToken cancellationToken = default);
}
