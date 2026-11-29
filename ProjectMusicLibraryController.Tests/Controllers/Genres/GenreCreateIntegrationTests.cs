using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers;

public class GenreCreateIntegrationTests
{
    [Fact]
    public async Task CreateGenre_ValidRequest_ReturnsCreated()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(x => x.CreateGenreAsync(
                It.IsAny<GenreDto.GenreCreateRequestDTO>()))
            .ReturnsAsync(new GenreDto.GenreResponseDTO(1, "Rock", 3));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);

        });
        var request = new GenreDto.GenreCreateRequestDTO
        {
            Name = "Rock"
        };
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1.0/Genre", request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        mockGenreService.Verify(
            service => service.CreateGenreAsync(
                It.Is<GenreDto.GenreCreateRequestDTO>(
                    dto => dto.Name == "Rock")),
            Times.Once);        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task CreateGenre_EmptyName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);

        });
        using var client = factory.CreateClient();
        var request = new GenreDto.GenreCreateRequestDTO()
        {
            Name = ""
        };
        var response = await client.PostAsJsonAsync("/api/v1.0/Genre", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService.Verify(service => service.CreateGenreAsync(request), Times.Never);
    }
    [Fact]
    public async Task CreateGenre_WhitespaceName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);

        });
        using var client = factory.CreateClient();
        var request = new GenreDto.GenreCreateRequestDTO()
        {
            Name = "  "
        };
        var response = await client.PostAsJsonAsync("/api/v1.0/Genre", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService.Verify(service => service.CreateGenreAsync(request), Times.Never);
    }

    [Fact]
    public async Task CreateGenre_NullName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);

        });
        using var client = factory.CreateClient();
        var request = new GenreDto.GenreCreateRequestDTO()
        {
            Name = null!
        };
        var response = await client.PostAsJsonAsync("/api/v1.0/Genre", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService.Verify(service => service.CreateGenreAsync(request), Times.Never);
    }

    [Fact]
    public async Task CreateGenre_MissingName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);

        });
        using var client = factory.CreateClient();
        var request = new GenreDto.GenreCreateRequestDTO()
        {
        };
        var response = await client.PostAsJsonAsync("/api/v1.0/Genre", request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService.Verify(service => service.CreateGenreAsync(request), Times.Never);
    }
    
}