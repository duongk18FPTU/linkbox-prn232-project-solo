using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace LinkBox.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto)
    {
        var identifier = loginDto.Username.Trim().ToLowerInvariant();

        var user = await _userRepository.GetByUsernameOrEmailAsync(identifier);

        if (user == null)
        {
            // Constant-time dummy verification to prevent timing-based enumeration
            var dummy = new User();
            _passwordHasher.HashPassword(dummy, loginDto.Password);
            return null;
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role.ToString(),
            Token = token
        };
    }

    public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterRequestDto registerDto)
    {
        var normalizedUsername = registerDto.Username.Trim().ToLowerInvariant();
        var normalizedEmail = registerDto.Email.Trim().ToLowerInvariant();

        if (await _userRepository.UsernameExistsAsync(normalizedUsername))
        {
            return (false, "Username is already taken. Please choose another one.");
        }

        if (await _userRepository.EmailExistsAsync(normalizedEmail))
        {
            return (false, "Email address is already registered.");
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow
        };

        // Hash the password before storing
        user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

        await _userRepository.CreateAsync(user);
        return (true, null);
    }

    public async Task<UserProfileDto?> GetProfileAsync(int userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null) return null;

        return new UserProfileDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            AvatarUrl = user.AvatarUrl,
            Role = user.Role.ToString(),
            CreatedAt = user.CreatedAt
        };
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key is not configured.");
        var issuer = jwtSettings["Issuer"] ?? "LinkBoxAPI";
        var audience = jwtSettings["Audience"] ?? "LinkBoxClient";
        var expiresInMinutes = int.TryParse(jwtSettings["ExpiresInMinutes"], out var mins) ? mins : 60;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim("username", user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    /// <summary>
    /// Find-or-create a User account from a Google OAuth2 identity.
    /// If the email is already in the system, logs them in.
    /// If not, creates a new account with a placeholder password hash.
    /// Always returns an AuthResponseDto with a valid JWT.
    /// </summary>
    public async Task<AuthResponseDto> GoogleLoginAsync(GoogleLoginDto dto)
    {
        var normalizedEmail = dto.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (user is null)
        {
            // Auto-generate a clean, unique username without accents or illegal chars.
            var baseUsername = GenerateCleanUsername(dto.Name, normalizedEmail);

            var username = baseUsername;
            var suffix = 1;
            while (await _userRepository.UsernameExistsAsync(username))
            {
                username = $"{baseUsername}{suffix++}";
            }

            user = new User
            {
                Email      = normalizedEmail,
                Username   = username,
                // Sentinel value — Google users cannot log in with password.
                PasswordHash = "__google__",
                AvatarUrl  = dto.AvatarUrl,
                Role       = UserRole.User,
                CreatedAt  = DateTime.UtcNow
            };

            user = await _userRepository.CreateAsync(user);
        }
        else if (dto.AvatarUrl is not null && user.AvatarUrl != dto.AvatarUrl)
        {
            // Keep avatar in sync with Google profile photo.
            user.AvatarUrl = dto.AvatarUrl;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);
        }

        var token = GenerateJwtToken(user);

        return new AuthResponseDto
        {
            Token    = token,
            UserId   = user.Id,
            Username = user.Username,
            Email    = user.Email,
            Role     = user.Role.ToString()
        };
    }

    private static string GenerateCleanUsername(string? name, string email)
    {
        var source = !string.IsNullOrWhiteSpace(name) ? name : email.Split('@')[0];
        
        // Remove Vietnamese accent marks (e.g. Thanh Dương Nguyễn -> Thanh Duong Nguyen)
        var normalized = RemoveVietnameseAccents(source).ToLowerInvariant();
        
        // Retain only valid username characters: a-z, 0-9, dot and underscore
        var clean = new string(normalized.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '.').ToArray());

        // Fallback to email prefix if clean string is empty or shorter than 3 chars
        if (clean.Length < 3)
        {
            var emailPrefix = RemoveVietnameseAccents(email.Split('@')[0]).ToLowerInvariant();
            clean = new string(emailPrefix.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '.').ToArray());
            if (clean.Length < 3) clean = "user" + Random.Shared.Next(1000, 9999);
        }

        if (clean.Length > 40) clean = clean[..40];

        return clean;
    }

    private static string RemoveVietnameseAccents(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        text = text.Replace('đ', 'd').Replace('Đ', 'D');
        var normalizedString = text.Normalize(NormalizationForm.FormD);
        var stringBuilder = new StringBuilder();

        foreach (var c in normalizedString)
        {
            var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
            if (unicodeCategory != UnicodeCategory.NonSpacingMark)
            {
                stringBuilder.Append(c);
            }
        }

        return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
    }
}
