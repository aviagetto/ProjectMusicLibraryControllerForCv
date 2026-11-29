using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers.Tracks;

public class TrackBulkCreateIntegrationTests
{
    [Fact]
    public async Task BulkCreateTracks_ValidRequest_ReturnsCreated()
    {
        var request = new List<TrackDto.TrackCreateRequestDTO>
        {
            new()
            {
                AlbumId = 1,
                Title = "Track One",
                Duration = TimeSpan.FromMinutes(3),
                TrackNumber = 1
            },
            new()
            {
                AlbumId = 2,
                Title = "Track Two",
                Duration = TimeSpan.FromMinutes(4),
                TrackNumber = 1
            }
        };

        var mockTrackService = new Mock<ITrackService>();

        mockTrackService
            .Setup(service => service.CreateTracksAsync(
                It.IsAny<List<TrackDto.TrackCreateRequestDTO>>()))
            .ReturnsAsync(new List<TrackDto.TrackResponseDTO>
            {
                new(10, "Track One", TimeSpan.FromMinutes(3), 1, 1, "Album One"),
                new(11, "Track Two", TimeSpan.FromMinutes(4), 1, 2, "Album Two")
            });
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track/bulk",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        mockTrackService.Verify(
            service => service.CreateTracksAsync(
                It.Is<List<TrackDto.TrackCreateRequestDTO>>(tracks =>
                    tracks.Count == 2 &&
                    tracks.Select(track => track.AlbumId)
                        .ToHashSet()
                        .SetEquals(new[] { 1, 2 }))),
            Times.Once);
    }

    [Fact]
    public async Task BulkCreateTracks_AlbumNotFound_ReturnsNotFound()
    {
        var request = new List<TrackDto.TrackCreateRequestDTO>
        {
            new()
            {
                AlbumId = 1,
                Title = "Track One",
                Duration = TimeSpan.FromMinutes(3),
                TrackNumber = 1
            },
            new()
            {
                AlbumId = 2,
                Title = "Track Two",
                Duration = TimeSpan.FromMinutes(4),
                TrackNumber = 1
            }
        };

        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(service => service.CreateTracksAsync(
                It.IsAny<List<TrackDto.TrackCreateRequestDTO>>()))
            .ReturnsAsync((List<TrackDto.TrackResponseDTO>?)null);
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track/bulk",
            request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTracksAsync(
                It.Is<List<TrackDto.TrackCreateRequestDTO>>(tracks =>
                    tracks.Count == 2 &&
                    tracks.Select(track => track.AlbumId)
                        .ToHashSet()
                        .SetEquals(new[] { 1, 2 }))),
            Times.Once);
    }

    [Fact]
    public async Task BulkCreateTracks_EmptyList_ReturnsCreated()
    {
        var mockTrackService = new Mock<ITrackService>();
        
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);

            }
        );
        mockTrackService
            .Setup(service => service.CreateTracksAsync(
                It.IsAny<List<TrackDto.TrackCreateRequestDTO>>()))
            .ReturnsAsync(new List<TrackDto.TrackResponseDTO>());

        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track/bulk",
            new List<TrackDto.TrackCreateRequestDTO>());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        mockTrackService.Verify(
            service => service.CreateTracksAsync(
                It.Is<List<TrackDto.TrackCreateRequestDTO>>(tracks =>
                    tracks.Count == 0)),
            Times.Once);
    }

    [Fact]
    public async Task BulkCreateTracks_UserRole_ReturnsForbidden()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track/bulk",
            new List<TrackDto.TrackCreateRequestDTO>());
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task BulkCreateTracks_Unauthenticated_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track/bulk",
            new List<TrackDto.TrackCreateRequestDTO>());
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}