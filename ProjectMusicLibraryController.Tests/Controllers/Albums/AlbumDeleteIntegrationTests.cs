using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Tests.ApiFactories;
namespace ProjectMusicLibraryController.Tests.Controllers;

public class AlbumDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteAlbum_UserRole_ReturnsForbidden()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync(
            "/api/v1.0/Album/1");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockAlbumService.Verify(
            x => x.DeleteAlbumAsync(It.IsAny<int>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteAlbum_Unauthenticated_ReturnsUnauthorized()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync(
            "/api/v1.0/Album/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockAlbumService.Verify(
            x => x.DeleteAlbumAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAlbum_Exists_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            }
        );
        using var client = factory.CreateClient();
        mockAlbumService
            .Setup(service => service.DeleteAlbumAsync(1))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));

        var response = await client.DeleteAsync("/api/v1.0/Album/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        mockAlbumService.Verify(
            service => service.DeleteAlbumAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAlbum_NotFound_ReturnsNotFound()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            }
        );
        mockAlbumService.Setup(x => x.DeleteAlbumAsync(It.IsAny<int>()))
            .ReturnsAsync(new AlbumResult(AlbumStatus.NotFound));
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync(
            "/api/v1.0/Album/1");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockAlbumService.Verify(
            x => x.DeleteAlbumAsync(It.IsAny<int>()),
            Times.Once);
    }
    [Fact]
    public async Task DeleteAlbum_InvalidId_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            }
        );
        mockAlbumService.Setup(x => x.DeleteAlbumAsync(-1))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidId));
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync(
            "/api/v1.0/Album/-1");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockAlbumService.Verify(
            x => x.DeleteAlbumAsync(-1),
            Times.Once);
    }
    
}