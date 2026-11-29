using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using Moq;
using ProjectMusicLibraryController.Services;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace ProjectMusicLibraryController.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterUser_NewUsername_StoresHashedPassword()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        User? savedUser = null;

        mockRepository
            .Setup(repository => repository.GetUserByUsernameAsync("test"))
            .ReturnsAsync((User?)null);

        mockRepository
            .Setup(repository => repository.AddAsync(It.IsAny<User>()))
            .Callback<User>(user => savedUser = user)
            .Returns(Task.CompletedTask);

        var service = new AuthService(
            mockRepository.Object,
            mockConfiguration.Object);

        var request = new AuthDto.RegisterRequestDTO
        {
            Username = "test",
            Password = "testPassword"
        };

        var result = await service.RegisterUserAsync(request);

        Assert.Equal(AuthStatus.Ok, result.Status);
        Assert.NotNull(savedUser);
        Assert.Equal("test", savedUser.Username);
        Assert.NotEqual(request.Password, savedUser.PasswordHash);

        var hasher = new PasswordHasher<User>();
        Assert.Equal(
            PasswordVerificationResult.Success,
            hasher.VerifyHashedPassword(
                savedUser,
                savedUser.PasswordHash,
                request.Password));

        mockRepository.Verify(
            repository => repository.AddAsync(It.IsAny<User>()),
            Times.Once);
    }

    [Fact]
    public async Task RegisterUser_ExistingUsername_ReturnsUsernameTaken()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        User savedUser = new User { Username = "test" };
        var service = new AuthService(
            mockRepository.Object,
            mockConfiguration.Object);

        var request = new AuthDto.RegisterRequestDTO
        {
            Username = "test",
            Password = "testPassword"
        };
        mockRepository
            .Setup(repository => repository.GetUserByUsernameAsync("test"))
            .ReturnsAsync(savedUser);

        var result = await service.RegisterUserAsync(request);

        Assert.Equal(AuthStatus.UsernameTaken, result.Status);

        mockRepository.Verify(
            repository => repository.AddAsync(It.IsAny<User>()),
            Times.Never);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsToken()
    {
        var request = new AuthDto.LoginRequestDTO("test", "123123");
        var user = new User
        {
            Id = 7,
            Username = "test",
            Role = "User"
        };

        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        var mockRepository = new Mock<IAuthRepository>();
        mockRepository
            .Setup(repository => repository.GetUserByUsernameAsync("test"))
            .ReturnsAsync(user);

        var mockConfiguration =
            new Mock<Microsoft.Extensions.Configuration.IConfiguration>();

        mockConfiguration.Setup(config => config["Jwt:Key"])
            .Returns("test-secret-key-long-enough-for-hmac-sha256-123456");
        mockConfiguration.Setup(config => config["Jwt:Issuer"])
            .Returns("test-issuer");
        mockConfiguration.Setup(config => config["Jwt:Audience"])
            .Returns("test-audience");

        var service = new AuthService(
            mockRepository.Object,
            mockConfiguration.Object);

        var result = await service.LoginAsync(request);

        Assert.Equal(AuthStatus.Ok, result.Status);
        Assert.False(string.IsNullOrWhiteSpace(result.Token));

        var token = new JwtSecurityTokenHandler()
            .ReadJwtToken(result.Token);

        Assert.Equal("test-issuer", token.Issuer);
        Assert.Contains("test-audience", token.Audiences);
        Assert.Contains(token.Claims, claim =>
            claim.Type == ClaimTypes.Name && claim.Value == "test");
        Assert.Contains(token.Claims, claim =>
            claim.Type == ClaimTypes.Role && claim.Value == "User");

        mockRepository.Verify(
            repository => repository.GetUserByUsernameAsync("test"),
            Times.Once);
    }

    [Fact]
    public async Task Login_UnknownUsername_ReturnsInvalidCredentials()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        AuthService service = new AuthService(
            mockRepository.Object,
            mockConfiguration.Object);
        mockRepository
            .Setup(repository => repository.GetUserByUsernameAsync("test"))
            .ReturnsAsync((User?)null);

        var result = await service.LoginAsync(
            new AuthDto.LoginRequestDTO("test", "test"));

        Assert.Equal(AuthStatus.InvalidCredentials, result.Status);

        mockRepository.Verify(
            repository => repository.GetUserByUsernameAsync("test"),
            Times.Once);
    }

    [Fact]
    public async Task Login_WrongPassword_ReturnsInvalidCredentials()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        AuthService service =
            new AuthService(
                mockRepository.Object,
                mockConfiguration.Object);
        var user = new User { Id = 7, Username = "test", Role = "User" };
        var hasher = new PasswordHasher<User>();
        user.PasswordHash = hasher.HashPassword(user, "correct-password");

        mockRepository
            .Setup(repository => repository.GetUserByUsernameAsync("test"))
            .ReturnsAsync(user);

        var result = await service.LoginAsync(
            new AuthDto.LoginRequestDTO("test", "wrong-password"));

        Assert.Equal(AuthStatus.InvalidCredentials, result.Status);
        Assert.Null(result.Token);
        mockRepository.Verify(
            repository => repository.GetUserByUsernameAsync("test"),
            Times.Once);
    }

    [Fact]
    public async Task UpdateRole_UserExists_UpdatesRoleAndSaves()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        AuthService service =
            new AuthService(
                mockRepository.Object,
                mockConfiguration.Object);
        var request = new AuthDto.UpdateRoleRequestDTO("Admin");
        var user = new User { Id = 7, Username = "test", Role = "User" };
        mockRepository
            .Setup(repository => repository.GetUserByIdAsync(7))
            .ReturnsAsync(user);
        var result = await service.UpdateRoleAsync(request, 7);
        Assert.Equal(AuthStatus.Ok, result.Status);
        Assert.Equal("Admin", user.Role);
        mockRepository.Verify(
            repository => repository.GetUserByIdAsync(7),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateRole_InvalidRole_ReturnsInvalidRole()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        AuthService service =
            new AuthService(
                mockRepository.Object,
                mockConfiguration.Object);
        var request = new AuthDto.UpdateRoleRequestDTO("Someone");
        var user = new User { Id = 7, Username = "test", Role = "User" };
        mockRepository
            .Setup(repository => repository.GetUserByIdAsync(7))
            .ReturnsAsync(user);
        var result = await service.UpdateRoleAsync(request, 7);
        Assert.Equal(AuthStatus.InvalidRole, result.Status);
        Assert.Equal("User", user.Role);
        mockRepository.Verify(
            repository => repository.GetUserByIdAsync(7),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task UpdateRole_UserNotFound_ReturnsUserNotFound()
    {
        var mockRepository = new Mock<IAuthRepository>();
        var mockConfiguration = new Mock<IConfiguration>();
        AuthService service =
            new AuthService(
                mockRepository.Object,
                mockConfiguration.Object);
        var request = new AuthDto.UpdateRoleRequestDTO("Admin");
        mockRepository
            .Setup(repository => repository.GetUserByIdAsync(999))
            .ReturnsAsync((User?)null);
        var result = await service.UpdateRoleAsync(request, 999);
        Assert.Equal(AuthStatus.UserNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetUserByIdAsync(999),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }
}