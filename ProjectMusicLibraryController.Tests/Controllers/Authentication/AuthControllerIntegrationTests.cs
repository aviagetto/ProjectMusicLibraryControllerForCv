using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.Services;
using ProjectMusicLibraryController.Tests.ApiFactories;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace ProjectMusicLibraryController.Tests.Controllers.Authentication;

public class AuthControllerIntegrationTests
{
    [Fact]
    public async Task Register_NewUser_ReturnsNoContent()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.RegisterUserAsync(It.IsAny<AuthDto.RegisterRequestDTO>()))
            .ReturnsAsync(new AuthResult(AuthStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton<IAuthService>(mockAuthService.Object);
        });
        using var client = factory.CreateClient();

        var request = new AuthDto.RegisterRequestDTO
        {
            Username = "testUser",
            Password = "testPassword123"
        };
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/auth/register",
            request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockAuthService
            .Verify(x => x.RegisterUserAsync(It.IsAny<AuthDto.RegisterRequestDTO>()), Times.Once);
    }

    [Fact]
    public async Task Register_UsernameTaken_ReturnsConflict()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.RegisterUserAsync(It.IsAny<AuthDto.RegisterRequestDTO>()))
            .ReturnsAsync(new AuthResult(AuthStatus.UsernameTaken));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }
        );

        using var client = factory.CreateClient();

        var request = new AuthDto.RegisterRequestDTO
        {
            Username = "testUser",
            Password = "testPassword123"
        };

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/auth/register",
            request);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        mockAuthService
            .Verify(x => x.RegisterUserAsync(It.IsAny<AuthDto.RegisterRequestDTO>()), Times.Once);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsOkWithToken()
    {
        const string expectedToken = "test.jwt.token";

        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(service => service.LoginAsync(
                It.IsAny<AuthDto.LoginRequestDTO>()))
            .ReturnsAsync(new AuthResult(AuthStatus.Ok, expectedToken));

        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAuthService>();
            services.AddSingleton<IAuthService>(mockAuthService.Object);
        });

        using var client = factory.CreateClient();

        var request = new AuthDto.LoginRequestDTO(
            "testUser",
            "testPassword123");

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/auth/login",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content
            .ReadFromJsonAsync<AuthDto.AuthResponseDTO>();

        Assert.NotNull(body);
        Assert.Equal(expectedToken, body.Token);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsUnauthorized()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.LoginAsync(It.IsAny<AuthDto.LoginRequestDTO>()))
            .ReturnsAsync(new AuthResult(AuthStatus.InvalidCredentials));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }
        );
        using var client = factory.CreateClient();
        var request = new AuthDto.LoginRequestDTO("testUser", "testPassword123");

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/auth/login",
            request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockAuthService
            .Verify(x => x.LoginAsync(It.IsAny<AuthDto.LoginRequestDTO>()), Times.Once);
    }

    [Fact]
    public async Task UpdateUserRole_Unauthenticated_ReturnsUnauthorized()
    {
        var mockAuthService = new Mock<IAuthService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var request = new AuthDto.UpdateRoleRequestDTO("User");
        var response = await client.PatchAsJsonAsync(
            "/api/v1.0/auth/users/1/role",
            request);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserRole_UserRole_ReturnsForbidden()
    {
        var mockAuthService = new Mock<IAuthService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var request = new AuthDto.UpdateRoleRequestDTO("User");
        var response = await client.PatchAsJsonAsync(
            "/api/v1.0/auth/users/1/role",
            request);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserRole_InvalidRole_ReturnsBadRequest()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.UpdateRoleAsync(It.IsAny<AuthDto.UpdateRoleRequestDTO>(), 1))
            .ReturnsAsync(new AuthResult(AuthStatus.InvalidRole));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }
        );
        using var client = factory.CreateClient();
        var request = new AuthDto.UpdateRoleRequestDTO("StrangeRole");
        var response = await client.PatchAsJsonAsync(
            "/api/v1.0/auth/users/1/role",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserRole_UserNotFound_ReturnsNotFound()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.UpdateRoleAsync(It.IsAny<AuthDto.UpdateRoleRequestDTO>(), 999))
            .ReturnsAsync(new AuthResult(AuthStatus.UserNotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }
        );
        var content = new AuthDto.UpdateRoleRequestDTO("User");
        using var client = factory.CreateClient();
        var response = await client.PatchAsJsonAsync(
            "/api/v1.0/auth/users/999/role", content);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateUserRole_AdminRole_ReturnsNoContent()
    {
        var mockAuthService = new Mock<IAuthService>();
        mockAuthService
            .Setup(x => x.UpdateRoleAsync(It.IsAny<AuthDto.UpdateRoleRequestDTO>(), 1))
            .ReturnsAsync(new AuthResult(AuthStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAuthService>();
                services.AddSingleton<IAuthService>(mockAuthService.Object);
            }, role: "Admin"
        );
        using var client = factory.CreateClient();
        var request = new AuthDto.UpdateRoleRequestDTO("User");
        var response = await client.PatchAsJsonAsync(
            "/api/v1.0/auth/users/1/role", request);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }
}