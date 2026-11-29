using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

public class GenrePatchIntegrationTests
{
    [Fact]
    public async Task PatchGenre_Name_DeserializeRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IGenreService>();
            services.AddSingleton(mockGenreService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": "rock"}""",
            Encoding.UTF8,
            "application/json"
        );
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Name.IsSpecified);
        Assert.Equal("rock", capturedRequest.Name.Value);
    }

    [Fact]
    public async Task PatchGenre_NullName_DeserializesRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": null}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content
        );
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.Null(capturedRequest.Name.Value);
        Assert.True(capturedRequest.Name.IsSpecified);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchGenre_EmptyRequest_DeserializesRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content
        );
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchGenre_EmptyName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidName));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": ""}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content
        );
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchGenre_WhitespaceName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidName));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": " "}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content
        );
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchGenre_InvalidJson_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        GenreDto.GenreUpdateRequestDto? capturedRequest = null;
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .Callback<int, GenreDto.GenreUpdateRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidRequest));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{",,,,"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/1", content
        );
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Never);
    }

    [Fact]
    public async Task PatchGenre_InvalidId_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(x => x.UpdateGenreAsync(-1, It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": "Rock"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/-1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(-1, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Never);
    }

    [Fact]
    public async Task PatchGenre_NonExistingGenre_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        mockGenreService
            .Setup(x => x.UpdateGenreAsync(999, It.IsAny<GenreDto.GenreUpdateRequestDto>()))
            .ReturnsAsync(new GenreResult(GenreStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IGenreService>();
                services.AddSingleton(mockGenreService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": "Rock"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Genre/999", content);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockGenreService
            .Verify(x => x.UpdateGenreAsync(999, It.IsAny<GenreDto.GenreUpdateRequestDto>()), Times.Once);
    }
    
}