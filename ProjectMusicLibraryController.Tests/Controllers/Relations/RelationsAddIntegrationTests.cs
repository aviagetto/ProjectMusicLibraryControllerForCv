using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Relations;

public class RelationsAddIntegrationTests
{
    [Fact]
    public async Task PostAddGenreToArtist_ValidIds_ReturnsOk()
    {
        var mockRelationsService = new Mock<IRelationsService>();

        mockRelationsService
            .Setup(service => service.AddGenreToArtistAsync(7, 3))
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
        });

        using var client = factory.CreateClient();

        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3",
            content: null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Once);
    }

    [Fact]
    public async Task PostAddGenreToArtist_ArtistNotFound_ReturnsNotFound()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.AddGenreToArtistAsync(7, 3))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.ArtistNotFound));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3",
            content: null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Once);
    }

    [Fact]
    public async Task PostAddGenreToArtist_GenreNotFound_ReturnsNotFound()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.AddGenreToArtistAsync(7, 3))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.GenreNotFound));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3",
            content: null);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Once);
    }

    [Fact]
    public async Task PostAddGenreToArtist_AlreadyLinked_ReturnsConflict()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.AddGenreToArtistAsync(7, 3))
            .ReturnsAsync(new RelationsResult(
                RelationsStatus.AlreadyLinked));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3",
            content: null);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Once);
    }

    [Fact]
    public async Task PostAddGenreToArtist_UserRole_ReturnsForbidden()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Never);
    }

    [Fact]
    public async Task PostAddGenreToArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IRelationsService>();
            services.AddSingleton(mockRelationsService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/7/genres/3", content: null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(7, 3),
            Times.Never);
    }

    [Fact]
    public async Task PostAddGenreToArtist_InvalidIds_ReturnsBadRequest()
    {
        var mockRelationsService = new Mock<IRelationsService>();
        mockRelationsService
            .Setup(service => service.AddGenreToArtistAsync(-1, 0))
            .ReturnsAsync(new RelationsResult(RelationsStatus.InvalidIds));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IRelationsService>();
                services.AddSingleton(mockRelationsService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1/Relations/-1/genres/0", content: null);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockRelationsService.Verify(
            service => service.AddGenreToArtistAsync(-1, 0),
            Times.Never);
    }

}