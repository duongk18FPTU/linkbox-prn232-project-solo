using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.Repositories;
using LinkBox.Services.Interfaces;

namespace LinkBox.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;

    public AuthService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto)
    {
        // Placeholder implementation to be fully coded during the authentication feature phase
        var user = await _userRepository.GetByEmailAsync(loginDto.Email);
        if (user == null || user.PasswordHash != loginDto.Password) // Simple check, to be updated with hashing later
        {
            return null;
        }

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email,
            FullName = user.FullName,
            Role = user.Role.ToString(),
            Token = "dummy-jwt-token" // Placeholder
        };
    }

    public async Task<bool> RegisterAsync(RegisterRequestDto registerDto)
    {
        if (await _userRepository.EmailExistsAsync(registerDto.Email))
        {
            return false;
        }

        var user = new LinkBox.BusinessObjects.Entities.User
        {
            Email = registerDto.Email,
            PasswordHash = registerDto.Password, // Simple storage, to be hashed later
            FullName = registerDto.FullName,
            Role = LinkBox.BusinessObjects.Enums.UserRole.User
        };

        await _userRepository.CreateAsync(user);
        return true;
    }
}
