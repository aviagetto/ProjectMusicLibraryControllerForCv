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

public class AlbumCreateIntegrationTests
{
    [Fact]
    public async Task CreateAlbum_UserRole_ReturnsForbidden()
    {
        await using var factory = new TestApiFactory(
            services => { },
            role: "User");

        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Album",
            new
            {
                title = "Test Album",
                artistId = 1
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
    [Fact]
    public async Task CreateAlbum_AdminRole_ReturnsCreated()
    {
        var mockAlbumService = new Mock<IAlbumService>();

        var createdAlbum =
            new AlbumDto.AlbumResponseDto(1, "Runaway", "Scrim", new List<string>(), new DateTime(2026, 5, 25), 2);

        mockAlbumService
            .Setup(x => x.CreateAlbumAsync(
                It.IsAny<AlbumDto.CreateAlbumRequestDto>()))
            .ReturnsAsync(createdAlbum);
        await using var factory = new TestApiFactory(
            services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            },
            role: "Admin");

        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Album",
            new
            {
                title = "Test Album",
                artistId = 1
            });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        mockAlbumService.Verify(
            x => x.CreateAlbumAsync(It.IsAny<AlbumDto.CreateAlbumRequestDto>()),
            Times.Once);
    }
    [Fact]
    public async Task CreateAlbum_Unauthenticated_ReturnsUnauthorized()
    {
        await using var factory = new TestApiFactory(services => { },
            isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Album",
            new
            {
                title = "Test Album",
                artistId = 1
            });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}