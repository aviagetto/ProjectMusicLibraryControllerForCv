using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers.Tracks;

public class TrackDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteTrack_AdminRole_ReturnsNoContent()
    {
        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(service => service.DeleteTrackAsync(1))
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        }, role: "Admin");
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Track/1");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockTrackService
            .Verify(
                x => x.DeleteTrackAsync(1),
                Times.Once);
    }

    [Fact]
    public async Task DeleteTrack_NotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(service => service.DeleteTrackAsync(It.IsAny<int>()))
            .ReturnsAsync(new TrackResult(TrackStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);

            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Track/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockTrackService
            .Verify(
                x => x.DeleteTrackAsync(It.IsAny<int>()),
                Times.Once);
    }

    [Fact]
    public async Task DeleteTrack_UserRole_ReturnsForbidden()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Track/1");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        
    }

    [Fact]
    public async Task DeleteTrack_Unauthenticated_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddScoped(_ => mockTrackService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Track/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteTrack_InvalidId_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(service => service.DeleteTrackAsync(-1))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddScoped(_ => mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Track/-1");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService
            .Verify(
                x => x.DeleteTrackAsync(-1),
                Times.Once);
    }
}