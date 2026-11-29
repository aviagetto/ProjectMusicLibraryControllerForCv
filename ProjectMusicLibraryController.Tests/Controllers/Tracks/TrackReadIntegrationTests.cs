using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers.Tracks;

public class TrackReadIntegrationTests
{
    [Fact]
    public async Task GetTracks_UserRole_ReturnsOkAndTracks()
    {
        var mockTrackService = new Mock<ITrackService>();
        List<TrackDto.TrackResponseDTO> tracks = new List<TrackDto.TrackResponseDTO>
        {
            new TrackDto.TrackResponseDTO(1, "Fort Wayne", new TimeSpan(0, 3, 40), 3, 1, "Runaway")
        };
        mockTrackService
            .Setup(service => service.GetAllTracksAsync())
            .ReturnsAsync(tracks);
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Track");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockTrackService
            .Verify(
                service => service.GetAllTracksAsync(),
                Times.Once);
    }

    [Fact]
    public async Task GetTracks_Unauthenticated_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Track");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockTrackService
            .Verify(
                service => service.GetAllTracksAsync(),
                Times.Never);
    }

    [Fact]
    public async Task GetTrack_UserRole_ReturnsOkAndTrack()
    {
        var mockTrackService = new Mock<ITrackService>();
        var track = new TrackDto.TrackResponseDTO(1, "Fort Wayne", new TimeSpan(0, 3, 40), 3, 1, "Runaway");
        mockTrackService
            .Setup(service => service.GetTrackAsync(It.IsAny<int>()))
            .ReturnsAsync(track);
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Track/1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mockTrackService
            .Verify(
                service => service.GetTrackAsync(1),
                Times.Once);
    }

    [Fact]
    public async Task GetTrack_Unauthenticated_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Track/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockTrackService
            .Verify(
                service => service.GetTrackAsync(1),
                Times.Never);
    }

    [Fact]
    public async Task GetTrack_NotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.GetAsync("/api/v1.0/Track/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockTrackService
            .Verify(
                service => service.GetTrackAsync(1),
                Times.Never);
    }
}