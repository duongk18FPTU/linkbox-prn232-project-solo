using System.IdentityModel.Tokens.Jwt;
using System.Text;
using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Implementations;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace LinkBox.Tests;

public class AuthServiceTests
{
    private readonly IUserRepository _userRepo;
    private readonly IConfiguration _config;
    private readonly AuthService _authService;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthServiceTests()
    {
        _userRepo = Substitute.For<IUserRepository>();
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"]              = "test-secret-key-32-chars-minimum!!",
                ["Jwt:Issuer"]           = "TestIssuer",
                ["Jwt:Audience"]         = "TestAudience",
                ["Jwt:ExpiresInMinutes"] = "60"
            })
            .Build();

        _authService = new AuthService(_userRepo, _config);
    }

    [Fact]
    public async Task Register_HashesPasswordBeforeStoring()
    {
        _userRepo.UsernameExistsAsync(Arg.Any<string>()).Returns(false);
        _userRepo.EmailExistsAsync(Arg.Any<string>()).Returns(false);
        User? capturedUser = null;
        _userRepo.CreateAsync(Arg.Do<User>(u => capturedUser = u))
                 .Returns(c => c.ArgAt<User>(0));

        var dto = new RegisterRequestDto
        {
            Username = "testuser", Email = "test@linkbox.com",
            Password = "Password1", ConfirmPassword = "Password1"
        };

        await _authService.RegisterAsync(dto);

        Assert.NotNull(capturedUser);
        Assert.Equal("testuser", capturedUser!.Username);
        Assert.NotEqual("Password1", capturedUser.PasswordHash);
    }

    [Fact]
    public async Task Register_DuplicateUsername_ReturnsError()
    {
        _userRepo.UsernameExistsAsync("taken_user").Returns(true);

        var dto = new RegisterRequestDto
        {
            Username = "taken_user", Email = "new@linkbox.com",
            Password = "Password1", ConfirmPassword = "Password1"
        };

        var (success, error) = await _authService.RegisterAsync(dto);

        Assert.False(success);
        Assert.Contains("taken", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Register_DuplicateEmail_ReturnsError()
    {
        _userRepo.UsernameExistsAsync("newuser").Returns(false);
        _userRepo.EmailExistsAsync("exists@linkbox.com").Returns(true);

        var dto = new RegisterRequestDto
        {
            Username = "newuser", Email = "exists@linkbox.com",
            Password = "Password1", ConfirmPassword = "Password1"
        };

        var (success, error) = await _authService.RegisterAsync(dto);

        Assert.False(success);
        Assert.Contains("registered", error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_CorrectPassword_ReturnsTokenWithClaims()
    {
        var user = new User { Id = 1, Email = "user@linkbox.com", Username = "myuser", Role = UserRole.User };
        user.PasswordHash = _hasher.HashPassword(user, "Pass123");

        _userRepo.GetByUsernameOrEmailAsync("myuser").Returns(user);

        var dto = new LoginRequestDto { Username = "myuser", Password = "Pass123" };

        var result = await _authService.LoginAsync(dto);

        Assert.NotNull(result);
        Assert.Equal("myuser", result!.Username);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(result.Token);
        Assert.Equal("myuser", jwt.Claims.First(c => c.Type == "unique_name" || c.Type == "name" || c.Type == "username").Value);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsNull()
    {
        var user = new User { Id = 2, Email = "user2@linkbox.com", Username = "user2", Role = UserRole.User };
        user.PasswordHash = _hasher.HashPassword(user, "RightPass1");

        _userRepo.GetByUsernameOrEmailAsync("user2").Returns(user);

        var dto = new LoginRequestDto { Username = "user2", Password = "WrongPass1" };

        var result = await _authService.LoginAsync(dto);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetProfile_ReturnsProfileDtoWithUsername()
    {
        var user = new User
        {
            Id = 10, Email = "profile@linkbox.com", Username = "profuser",
            Role = UserRole.User, CreatedAt = DateTime.UtcNow
        };
        _userRepo.GetByIdAsync(10).Returns(user);

        var profile = await _authService.GetProfileAsync(10);

        Assert.NotNull(profile);
        Assert.Equal(10, profile!.Id);
        Assert.Equal("profuser", profile.Username);
        Assert.Equal("profile@linkbox.com", profile.Email);
    }
}
