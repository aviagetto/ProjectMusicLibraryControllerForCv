using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers.Tracks;

public class TrackPatchIntegrationTests
{
    [Fact]
    public async Task PatchTrackNumericAndDuration_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(
                7,
                It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"albumId": 26, "duration": "00:03:40"}""",
            Encoding.UTF8, "application/json"
        );
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.AlbumId.IsSpecified);
        Assert.Equal(26, capturedRequest.AlbumId.Value);
        Assert.True(capturedRequest.Duration.IsSpecified);
        Assert.Equal(new TimeSpan(0, 3, 40), capturedRequest.Duration.Value);
        Assert.False(capturedRequest.Title.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrackPartialRequest_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;

        mockTrackService
            .Setup(service => service.UpdateTrackAsync(
                7,
                It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));

        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"albumId": 26}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.Equal(26, capturedRequest.AlbumId.Value);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.True(capturedRequest.AlbumId.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_NullDuration_ReturnsNoContent_AndDeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(
                7,
                It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"duration": null}""",
            Encoding.UTF8,
            "application/json"
        );
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Duration.IsSpecified);
        Assert.Null(capturedRequest.Duration.Value);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.False(capturedRequest.TrackNumber.IsSpecified);
        Assert.Equal(null!, capturedRequest.Duration.Value);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_EmptyRequest_ReturnsNoContent()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(
                7,
                It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json"
        );
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.False(capturedRequest.AlbumId.IsSpecified);
        Assert.False(capturedRequest.TrackNumber.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_NullAlbumId_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"albumId": null}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.NotNull(capturedRequest);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Null(capturedRequest.AlbumId.Value);
        Assert.True(capturedRequest.AlbumId.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.TrackNumber.IsSpecified);
        Assert.Null(capturedRequest.AlbumId.Value);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_NullTitle_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"title": null}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Title.IsSpecified);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.Null(capturedRequest.Title.Value);
        Assert.False(capturedRequest.AlbumId.IsSpecified);
        Assert.False(capturedRequest.TrackNumber.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_ValidTitle_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"title": "runaway"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Title.IsSpecified);
        Assert.Equal("runaway", capturedRequest.Title.Value);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.TrackNumber.IsSpecified);
        Assert.False(capturedRequest.AlbumId.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_ValidTrackNumber_DeserializesRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"trackNumber": 2}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.TrackNumber.IsSpecified);
        Assert.Equal(2, capturedRequest.TrackNumber.Value);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        Assert.False(capturedRequest.AlbumId.IsSpecified);

        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_InvalidTrackNumber_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidTrackNumber));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"trackNumber": -2}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.TrackNumber.IsSpecified);
        Assert.False(capturedRequest.Duration.IsSpecified);
        Assert.False(capturedRequest.Title.IsSpecified);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_NonTimeDuration_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidDuration));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"duration": "not-a-time"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(capturedRequest);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Never);
    }

    [Fact]
    public async Task PatchTrack_InvalidDuration_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidDuration));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"duration": "00:00:00"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.NotNull(capturedRequest);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_InvalidJson_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"title": ,,,,,,,}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Never);
    }

    [Fact]
    public async Task PatchTrack_UserRole_ReturnsNoContent()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.UpdateTrackRequestDto? capturedRequest = null;
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(
                7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .Callback<int, TrackDto.UpdateTrackRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"trackNumber": 2}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }

    [Fact]
    public async Task PatchTrack_Unauthorized_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"trackNumber": 2}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Never);
    }

    [Fact]
    public async Task PatchTrack_NotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .ReturnsAsync(new TrackResult(TrackStatus.NotFound));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);

            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }
    [Fact]
    public async Task PatchTrack_InvalidId_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        mockTrackService
            .Setup(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidId));
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);

            }
        );
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1.0/Track/7",
            content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService
            .Verify(x => x.UpdateTrackAsync(7, It.IsAny<TrackDto.UpdateTrackRequestDto>()), Times.Once);
    }
}