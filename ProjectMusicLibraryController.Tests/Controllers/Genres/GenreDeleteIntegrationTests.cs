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
namespace ProjectMusicLibraryController.Tests.Genres;

public class GenreDeleteIntegrationTests
{
    [Fact]
    public async Task DeleteGenre_AdminRole_ReturnsNoContent()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(service => service.DeleteGenreAsync(It.IsAny<int>()))
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddScoped(_ => mockGenreService.Object);
        }, role: "Admin");
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(It.IsAny<int>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteGenre_UserRole_ReturnsForbidden()
    {
        var mockGenreService = new Mock<IGenreService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(It.IsAny<int>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteGenre_Unauthenticated_ReturnsUnauthorized()
    {
        var mockGenreService = new Mock<IGenreService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteGenre_NotFound_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(service => service.DeleteGenreAsync(It.IsAny<int>()))
            .ReturnsAsync(new GenreResult(GenreStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("api/v1.0/Genre/1");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(It.IsAny<int>()),
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteGenre_InvalidId_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(service => service.DeleteGenreAsync(-22))
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddScoped(_ => mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.DeleteAsync("api/v1.0/Genre/-22");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(-22),
            Times.Never);
    }
}