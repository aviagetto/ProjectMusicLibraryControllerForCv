using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers.Artists;

public class ArtistReadIntegrationTests
{
    [Fact]
    public async Task GetArtists_UserRole_ReturnsOk()
    {
        var mockArtistService = new Mock<IArtistService>();
        List<ArtistDto.ArtistResponseDto> artists = new List<ArtistDto.ArtistResponseDto>
        {
            new ArtistDto.ArtistResponseDto(7, "Deftones", "USA", new List<string>())
        };
        mockArtistService
            .Setup(service => service.GetArtistsAsync())
            .ReturnsAsync(artists);
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Artist");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockArtistService.Verify(
            service => service.GetArtistsAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetArtists_Unauthenticated_ReturnsUnauthorized()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Artist");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockArtistService.Verify(
            service => service.GetArtistsAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetArtist_UserRole_ReturnsOk()
    {
        var mockArtistService = new Mock<IArtistService>();
        var artist = new ArtistDto.ArtistResponseDto(7, "Deftones", "USA", new List<string>());
        mockArtistService
            .Setup(service => service.GetArtistAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Artist/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockArtistService.Verify(
            service => service.GetArtistAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task GetArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockArtistService.Verify(
            service => service.GetArtistAsync(1),
            Times.Never);
    }

    [Fact]
    public async Task GetArtist_NotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Artist/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}