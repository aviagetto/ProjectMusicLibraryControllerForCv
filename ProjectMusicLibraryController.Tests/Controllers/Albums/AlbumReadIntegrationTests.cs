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

public class AlbumReadIntegrationTests
{
    [Fact]
    public async Task GetAlbums_UserRole_ReturnsOk()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        List<AlbumDto.AlbumResponseDto> albums = new List<AlbumDto.AlbumResponseDto>
        {
            new AlbumDto.AlbumResponseDto(1, "Runaway", "Scrim", new List<string>(), new DateTime(2026, 5, 25), 2)
        };
        mockAlbumService
            .Setup(x => x.GetAllAlbumsAsync())
            .ReturnsAsync(albums);

        await using var factory = new TestApiFactory(
            services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            },
            role: "User");
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Album");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Runaway", albums[0].Title);
        mockAlbumService.Verify(
            x => x.GetAllAlbumsAsync(),
            Times.Once);
    }
    [Fact]
    public async Task GetAlbum_UserRole_ReturnsOk()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var dto = new AlbumDto.AlbumResponseDto(1, "Runaway", "Scrim", new List<string>(), new DateTime(2026, 5, 25),
            2);
        mockAlbumService
            .Setup(x => x.GetAlbumAsync(1))
            .ReturnsAsync(dto);
        await using var factory = new TestApiFactory(
            services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            },
            role: "User");
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Album/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockAlbumService.Verify(
            x => x.GetAlbumAsync(It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task GetAlbum_Anonymous_ReturnsUnauthorized()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Album/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockAlbumService.Verify(
            x => x.GetAlbumAsync(It.IsAny<int>()),
            Times.Never);
    }
    [Fact]
    public async Task GetAlbums_Anonymous_ReturnsUnauthorized()
    {
        var mockAlbumService = new Mock<IAlbumService>();

        await using var factory = new TestApiFactory(
            services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            },
            isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Album");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockAlbumService.Verify(
            x => x.GetAllAlbumsAsync(),
            Times.Never);
    }
}