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

namespace ProjectMusicLibraryController.Tests.Controllers.Genres;

public class GenreReadIntegrationTests
{
    [Fact]
    public async Task GetGenres_UserRole_ReturnsOk()
    {
        var mockGenreService = new Mock<IGenreService>();
        List<GenreDto.GenreResponseDTO> genres = new List<GenreDto.GenreResponseDTO>
        {
            new GenreDto.GenreResponseDTO(1, "Rock", 7)
        };
        mockGenreService
            .Setup(service => service.GetAllGenresAsync())
            .ReturnsAsync(genres);
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddScoped(_ => mockGenreService.Object);

        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Genre");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockGenreService.Verify(
            service => service.GetAllGenresAsync(),
            Times.Once);
    }
    [Fact]
    public async Task GetGenres_Unauthenticated_ReturnsUnauthorized()
    {
        var mockGenreService = new Mock<IGenreService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Genre");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockGenreService.Verify(
            service => service.GetAllGenresAsync(),
            Times.Never);
    }
    [Fact]
    public async Task GetGenre_UserRole_ReturnsOk()
    {
        var mockGenreService = new Mock<IGenreService>();
        var artist = new GenreDto.GenreResponseDTO(1, "Rock", 7);
        mockGenreService
            .Setup(service => service.GetGenreAsync(artist.Id))
            .ReturnsAsync(artist);
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockGenreService.Verify(
            service => service.GetGenreAsync(1),
            Times.Once);
    }
    [Fact]
    public async Task GetArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockGenreService = new Mock<IGenreService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Artist/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockGenreService.Verify(
            service => service.GetGenreAsync(1),
            Times.Never);
    }

    [Fact]
    public async Task GetGenre_NotFound_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockGenreService.Verify(
            service => service.GetGenreAsync(1),
            Times.Once);
    }
}