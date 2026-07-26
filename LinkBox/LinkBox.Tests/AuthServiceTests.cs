using System.IdentityModel.Tokens.Jwt;
using System.Text;
using LinkBox.BusinessObjects.DTOs.Auth;
using LinkBox.BusinessObjects.Entities;
using LinkBox.BusinessObjects.Enums;
using LinkBox.Repositories.Interfaces;
using LinkBox.Services.Exceptions;
using LinkBox.Services.Implementations;
using LinkBox.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace LinkBox.Tests;

public class AuthServiceTests
{
    private readonly IUserRepository _userRepo;
    private readonly IGoogleIdentityVerifier _googleIdentityVerifier;
    private readonly IConfiguration _config;
    private readonly AuthService _authService;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthServiceTests()
    {
        _userRepo = Substitute.For<IUserRepository>();
        _googleIdentityVerifier = Substitute.For<IGoogleIdentityVerifier>();
        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"]              = "test-secret-key-32-chars-minimum!!",
                ["Jwt:Issuer"]           = "TestIssuer",
                ["Jwt:Audience"]         = "TestAudience",
                ["Jwt:ExpiresInMinutes"] = "60"
            })
            .Build();

        _authService = new AuthService(
            _userRepo,
            _config,
            _googleIdentityVerifier);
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
    public async Task Login_WeakJwtKey_ThrowsConfigurationError()
    {
        var weakConfiguration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "too-short",
                ["Jwt:Issuer"] = "TestIssuer",
                ["Jwt:Audience"] = "TestAudience"
            })
            .Build();
        var service = new AuthService(
            _userRepo,
            weakConfiguration,
            _googleIdentityVerifier);
        var user = new User
        {
            Id = 3,
            Email = "secure@linkbox.com",
            Username = "secureuser",
            Role = UserRole.User
        };
        user.PasswordHash = _hasher.HashPassword(user, "Pass123");
        _userRepo.GetByUsernameOrEmailAsync("secureuser").Returns(user);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.LoginAsync(
                new LoginRequestDto
                {
                    Username = "secureuser",
                    Password = "Pass123"
                }));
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

    [Fact]
    public async Task GoogleLogin_InvalidAccessToken_ThrowsUnauthorized()
    {
        _googleIdentityVerifier.VerifyAsync(
                "invalid-token",
                Arg.Any<CancellationToken>())
            .Returns((VerifiedGoogleIdentity?)null);

        var dto = new GoogleLoginDto { AccessToken = "invalid-token" };

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _authService.GoogleLoginAsync(dto));

        await _userRepo.DidNotReceive().CreateAsync(Arg.Any<User>());
    }

    [Fact]
    public async Task GoogleLogin_UsesOnlyVerifiedIdentityToCreateUser()
    {
        var verifiedIdentity = new VerifiedGoogleIdentity(
            "google-subject",
            "Verified@LinkBox.com",
            "Verified Person",
            "https://lh3.googleusercontent.com/avatar");
        _googleIdentityVerifier.VerifyAsync(
                "verified-token",
                Arg.Any<CancellationToken>())
            .Returns(verifiedIdentity);
        _userRepo.GetByEmailAsync("verified@linkbox.com")
            .Returns((User?)null);
        _userRepo.UsernameExistsAsync("verifiedperson").Returns(false);

        User? capturedUser = null;
        _userRepo.CreateAsync(Arg.Do<User>(user => capturedUser = user))
            .Returns(call =>
            {
                var user = call.Arg<User>();
                user.Id = 42;
                return user;
            });

        var result = await _authService.GoogleLoginAsync(
            new GoogleLoginDto { AccessToken = "verified-token" });

        Assert.NotNull(capturedUser);
        Assert.Equal("verified@linkbox.com", capturedUser!.Email);
        Assert.Equal("verifiedperson", capturedUser.Username);
        Assert.Equal(42, result.UserId);
        Assert.NotEqual("__google__", capturedUser.PasswordHash);
        Assert.NotEmpty(Convert.FromBase64String(capturedUser.PasswordHash));
        Assert.False(string.IsNullOrWhiteSpace(result.Token));
    }
}
