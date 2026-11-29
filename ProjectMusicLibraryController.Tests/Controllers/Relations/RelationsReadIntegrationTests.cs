using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;
namespace ProjectMusicLibraryController.Tests.Relations;

public class RelationsReadIntegrationTests
{
     [Fact]
    public async Task GetGenresForArtist_ArtistHasGenres_ReturnsOk()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.GetGenresForArtistAsync(7))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.Ok,
                new List<GenreDto.GenreResponseDTO>
                {
                    new(3, "Rock", 1)
                }));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/7/genres");
        var genres =
            await response.Content.ReadFromJsonAsync<List<GenreDto.GenreResponseDTO>>();

        Assert.NotNull(genres);
        Assert.NotEmpty(genres);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(7),
            Times.Once);
    }

    [Fact]
    public async Task GetGenresForArtist_NoGenres_ReturnsEmptyList()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.GetGenresForArtistAsync(7))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.Ok,
                new List<GenreDto.GenreResponseDTO>()));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/7/genres");
        var genres =
            await response.Content.ReadFromJsonAsync<List<GenreDto.GenreResponseDTO>>();

        Assert.NotNull(genres);
        Assert.Empty(genres);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(7),
            Times.Once);
    }

    [Fact]
    public async Task GetGenresForArtist_ArtistNotFound_ReturnsNotFound()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.GetGenresForArtistAsync(7))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.ArtistNotFound));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/7/genres");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(7), Times.Once);
    }

    [Fact]
    public async Task GetGenresForArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IRelationsService>();
                services.AddSingleton(mockRelationsService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/7/genres");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(7),
            Times.Never);
    }

    [Fact]
    public async Task GetGenresForArtist_ArtistHasGenres_ReturnsExpectedGenre()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        List<GenreDto.GenreResponseDTO> genres = new List<GenreDto.GenreResponseDTO>
        {
            new GenreDto.GenreResponseDTO(1, "Rock", 1),
            new GenreDto.GenreResponseDTO(2, "Metal", 1),
        };
        mockRelationsService
            .Setup(service => service.GetGenresForArtistAsync(7))
            .ReturnsAsync(new RelationsResult(RelationsStatus.Ok, genres));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IRelationsService>();
                services.AddSingleton(mockRelationsService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/7/genres");
        var actualGenres =
            await response.Content.ReadFromJsonAsync<List<GenreDto.GenreResponseDTO>>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(actualGenres);
        Assert.Equal(2, actualGenres.Count);
        Assert.Equal("Rock", actualGenres[0].Name);
        Assert.Equal(1, actualGenres[0].Id);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(7),
            Times.Once);
    }

    [Fact]
    public async Task GetGenresForArtist_InvalidArtistId_ReturnsBadRequest()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.GetGenresForArtistAsync(-1))
            .ReturnsAsync(new RelationsResult(RelationsStatus.InvalidArtistId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IRelationsService>();
                services.AddSingleton(mockRelationsService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync(
            "/api/v1/Relations/-1/genres");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockRelationsService.Verify(
            service => service.GetGenresForArtistAsync(-1),
            Times.Never);
    }
}