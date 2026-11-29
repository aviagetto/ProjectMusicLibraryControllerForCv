using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers;

public class AlbumPatchIntegrationTests
{
    [Fact]
    public async Task PatchAlbum_NumericAndDateFields_DeserializesRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;

        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));

        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();

        using var content = new StringContent(
            """{"artistId":26,"releaseDate":"2026-06-05"}""",
            Encoding.UTF8,
            "application/json");

        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        Assert.NotNull(capturedRequest);

        Assert.True(capturedRequest.ArtistId.IsSpecified);
        Assert.Equal(26, capturedRequest.ArtistId.Value);

        Assert.True(capturedRequest.ReleaseDate.IsSpecified);
        Assert.Equal(
            new DateTime(2026, 6, 5),
            capturedRequest.ReleaseDate.Value);

        Assert.False(capturedRequest.Title.IsSpecified);
    }

    [Fact]
    public async Task PatchAlbum_MissingFields_DeserializesRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;

        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));

        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"artistId": 26}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.Equal(26, capturedRequest.ArtistId.Value);
        Assert.False(capturedRequest.ReleaseDate.IsSpecified);
        Assert.True(capturedRequest.ArtistId.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
    }

    [Fact]
    public async Task PatchAlbum_NullFieldsAndResponse400_DeserializesRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidArtistId));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"releaseDate": null, "artistId": null}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.ArtistId.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.Equal(null!, capturedRequest.ArtistId.Value);
        Assert.True(capturedRequest.ReleaseDate.IsSpecified);
        Assert.Equal(null!, capturedRequest.ReleaseDate.Value);
    }

    [Fact]
    public async Task PatchAlbum_Title_DeserializesRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"title": "Runaway"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Title.IsSpecified);
        Assert.Equal("Runaway", capturedRequest.Title.Value);
    }

    [Fact]
    public async Task PatchAlbum_EmptyRequest_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockAlbumService.Verify(x => x.UpdateAlbumAsync(
            7,
            It.IsAny<AlbumDto.UpdateAlbumRequestDto>()
        ));
    }

    [Fact]
    public async Task PatchAlbum_InvalidJson_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(
                7,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"title": "Runaway",,,,}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockAlbumService.Verify(x => x.UpdateAlbumAsync(
            7,
            It.IsAny<AlbumDto.UpdateAlbumRequestDto>()
        ), Times.Never);
    }

    [Fact]
    public async Task PatchAlbum_AlbumNotFound_ReturnsNotFound()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(x => x.UpdateAlbumAsync(
                999,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/999",
            content);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PatchAlbum_InvalidReleaseDate_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(x => x.UpdateAlbumAsync(
                1,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidReleaseDate));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"releaseDate": "1899-12-31"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/1",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PatchAlbum_InvalidArtistId_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;
        mockAlbumService
            .Setup(x => x.UpdateAlbumAsync(
                1,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidArtistId));
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddSingleton(mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"artistId": -1}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Album/1",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PatchAlbum_ReleaseDateIsNullAndSpecified_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();

        AlbumDto.UpdateAlbumRequestDto? capturedRequest = null;

        mockAlbumService
            .Setup(x => x.UpdateAlbumAsync(
                1,
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .Callback<int, AlbumDto.UpdateAlbumRequestDto>((id, request) => capturedRequest = request)
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        using var content = new StringContent(
            """{"releaseDate": null}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Album/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.ReleaseDate.IsSpecified);
        Assert.Null(capturedRequest.ReleaseDate.Value);
        mockAlbumService.Verify(
            x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()),
            Times.Once);
    }
    

    [Fact]
    public async Task PatchAlbum_TitleIsNullAndSpecified_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        mockAlbumService.Setup(x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidTitle));
        using var content = new StringContent(
            """{"title": null}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Album/1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockAlbumService.Verify(
            x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()),
            Times.Once);
    }
    
    

    [Fact]
    public async Task PatchAlbum_MultipleFields_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        mockAlbumService.Setup(x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        using var content = new StringContent(
            """{"artistId": 1, "title":"Runaway"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IAlbumService>();
                services.AddScoped(_ => mockAlbumService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Album/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockAlbumService.Verify(
            x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchAlbum_UserRole_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        mockAlbumService.Setup(x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        using var content = new StringContent(
            """{"artistId": 1, "title":"Runaway"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Album/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task PatchAlbum_Unauthenticated_ReturnsUnauthorized()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        mockAlbumService.Setup(x => x.UpdateAlbumAsync(1, It.IsAny<AlbumDto.UpdateAlbumRequestDto>()))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        using var content = new StringContent(
            """{"artistId": 1, "title":"Runaway"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IAlbumService>();
            services.AddScoped(_ => mockAlbumService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Album/1", content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockAlbumService.Verify(
            x => x.UpdateAlbumAsync(
                It.IsAny<int>(),
                It.IsAny<AlbumDto.UpdateAlbumRequestDto>()),
            Times.Never);
    }
}