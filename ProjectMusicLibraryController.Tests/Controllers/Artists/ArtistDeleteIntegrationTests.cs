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

public class ArtistDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteArtist_AdminRole_ReturnsNoContent()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.DeleteArtistAsync(It.IsAny<int>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, role: "Admin");
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Artist/1");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockArtistService.Verify(
            service => service.DeleteArtistAsync(It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteArtist_UserRole_ReturnsForbidden()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Artist/1");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockArtistService.Verify(
            service => service.DeleteArtistAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Artist/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockArtistService.Verify(
            service => service.DeleteArtistAsync(1),
            Times.Never);
    }

    [Fact]
    public async Task DeleteArtist_NotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.DeleteArtistAsync(999))
            .ReturnsAsync(new ArtistResult(ArtistStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Artist/999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockArtistService.Verify(
            service => service.DeleteArtistAsync(999),
            Times.Once);
    }

    [Fact]
    public async Task DeleteArtist_InvalidId_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.DeleteArtistAsync(-22))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("/api/v1.0/Artist/-22");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.DeleteArtistAsync(-22),
            Times.Once);
    }
}