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

public class TrackCreateIntegrationTests
{
    [Fact]
    public async Task CreateTrack_InvalidAlbumId_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();

        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });

        using var client = factory.CreateClient();

        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = -1,
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never
        );
    }

    [Fact]
    public async Task CreateTrack_InvalidTrackNumber_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = -1
        };
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateTrack_InvalidDuration_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();

        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });

        using var client = factory.CreateClient();

        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Title = "Runaway",
            Duration = TimeSpan.FromSeconds(-1),
            TrackNumber = 1
        };

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never
        );
    }

    [Fact]
    public async Task CreateTrack_ValidRequest_ReturnsCreated()
    {
        var mockTrackService = new Mock<ITrackService>();
        TrackDto.TrackCreateRequestDTO? capturedRequest = null;
        mockTrackService
            .Setup(service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()))
            .Callback<TrackDto.TrackCreateRequestDTO>(request => capturedRequest = request)
            .ReturnsAsync(new TrackDto.TrackResponseDTO(
                1,
                "Runaway",
                new TimeSpan(0, 3, 40),
                1,
                1,
                "Graduation"));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });

        using var client = factory.CreateClient();

        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Once
        );
        Assert.NotNull(response.Headers.Location);
        Assert.NotNull(capturedRequest);
        Assert.Equal("Runaway", capturedRequest.Title);
        Assert.Equal(new TimeSpan(0, 3, 40), capturedRequest.Duration);
    }

    [Fact]
    public async Task CreateTrack_AlbumNotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<ITrackService>();
            services.AddSingleton(mockTrackService.Object);
        });
        using var client = factory.CreateClient();
        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };
        mockTrackService
            .Setup(service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateTrack_MissingTitle_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };
        mockTrackService
            .Setup(service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateTrack_MissingAlbumId_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var request = new TrackDto.TrackCreateRequestDTO
        {
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };
        mockTrackService
            .Setup(service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("RadioheadRadioheadRadioheadRadioheadRadioheadRadioheadRadioheadRadiohead")]
    public async Task CreateTrack_WhitespaceTitle_ReturnsBadRequest(string title)
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Track",
            new { title, albumId = 1, trackNumber = 1, duration = new TimeSpan(0, 3, 40) });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateTrack_UserRole_ReturnsForbidden()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1.0/Track",
            null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateTrack_Unauthorized_ReturnsUnauthorized()
    {
        var mockTrackService = new Mock<ITrackService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<ITrackService>();
                services.AddSingleton(mockTrackService.Object);
            }, isAuthenticated: false
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsync(
            "/api/v1.0/Track",
            null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockTrackService.Verify(
            service => service.CreateTrackAsync(
                It.IsAny<TrackDto.TrackCreateRequestDTO>()),
            Times.Never);
    }
    
}