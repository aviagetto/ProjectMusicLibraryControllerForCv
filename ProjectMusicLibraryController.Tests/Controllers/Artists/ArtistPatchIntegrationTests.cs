using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Tests.ApiFactories;

namespace ProjectMusicLibraryController.Tests.Controllers;

public class ArtistPatchIntegrationTests
{
    [Fact]
    public async Task PatchArtist_NameAndCountry_DeserializesRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(
                7,
                It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddSingleton(mockArtistService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": "deftones", "country": "usa"}""",
            Encoding.UTF8,
            "application/json"
        );
        var response = await client.PatchAsync(
            "/api/v1/Artist/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Name.IsSpecified);
        Assert.Equal("deftones", capturedRequest.Name.Value);
        Assert.Equal("usa", capturedRequest.Country.Value);
        Assert.True(capturedRequest.Country.IsSpecified);
    }

    [Fact]
    public async Task PatchArtist_Partial_DeserializesRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(
                7,
                It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((_, request) => capturedRequest = request)
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddSingleton(mockArtistService.Object);
        });
        using var client = factory.CreateClient();
        using var content = new StringContent(
            """{"name": "deftones"}""",
            Encoding.UTF8,
            "application/json");
        var response = await client.PatchAsync(
            "/api/v1/Artist/7",
            content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Name.IsSpecified);
        Assert.Equal("deftones", capturedRequest.Name.Value);
    }

    [Fact]
    public async Task PatchArtist_EmptyRequest_ReturnsNoContent()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((_, __) => capturedRequest = __)
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{}""",
            Encoding.UTF8,
            "application/json"
        );
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.False(capturedRequest.Name.IsSpecified);
        Assert.False(capturedRequest.Country.IsSpecified);
        mockArtistService.Verify(
            x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchArtist_NameIsNullAndSpecified_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidName));
        using var content = new StringContent(
            """{"name": null}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchArtist_CountryIsNullAndSpecified_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidCountry));
        using var content = new StringContent(
            """{"country": null}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        });
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchArtist_UserRole_ReturnsNoContent()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"name": "Radiohead","country": "UK"}""",
            Encoding.UTF8,
            "application/json"
        );
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }, role: "User"
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        mockArtistService.Verify(
            service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService.Setup(x => x.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"name": "Radiohead", "country":"UK"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.PatchAsync(
            "/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockArtistService.Verify(
            x => x.UpdateArtistAsync(
                It.IsAny<int>(),
                It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task PatchArtist_CountryIsSpecified_PassesCorrectValueToService()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(
                1,
                It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((id, request) => { capturedRequest = request; })
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"country": "UK"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Country.IsSpecified);
        Assert.Equal("UK", capturedRequest.Country.Value);
        Assert.False(capturedRequest.Name.IsSpecified);
    }

    [Fact]
    public async Task PatchArtist_NameIsNullAndSpecified_PassesNullToService()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((id, request) => { capturedRequest = request; })
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"name": null}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.True(capturedRequest.Name.IsSpecified);
        Assert.Null(capturedRequest.Name.Value);
        Assert.False(capturedRequest.Country.IsSpecified);
    }

    [Fact]
    public async Task PatchArtist_CountryIsNullAndSpecified_PassesNullToService()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((id, request) => { capturedRequest = request; })
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"country": null}""",
            Encoding.UTF8,
            "application/json"
        );
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.NotNull(capturedRequest);
        Assert.False(capturedRequest.Name.IsSpecified);
        Assert.True(capturedRequest.Country.IsSpecified);
        Assert.Null(capturedRequest.Country.Value);
    }

    [Fact]
    public async Task PatchArtist_InvalidJson_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((id, request) => { capturedRequest = request; })
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        using var content = new StringContent(
            """{"country": country,,,,,,,}""",
            Encoding.UTF8,
            "application/json"
        );
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(service => service.UpdateArtistAsync(1, null), Times.Never);
    }

    [Fact]
    public async Task PatchArtist_NegativeId_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(-1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .Callback<int, ArtistDto.UpdateArtistRequestDto>((id, request) => { capturedRequest = request; })
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidId));
        using var content = new StringContent(
            """{"name": "Radiohead","country": "UK"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/-1", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(service => service.UpdateArtistAsync(-1, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task PatchArtist_ArtistNotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        ArtistDto.UpdateArtistRequestDto? capturedRequest = null;
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(999, It.IsAny<ArtistDto.UpdateArtistRequestDto>()))
            .ReturnsAsync(new ArtistResult(ArtistStatus.NotFound));
        using var content = new StringContent(
            """{"name": "Radiohead", "country": "UK"}""",
            Encoding.UTF8,
            "application/json");
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PatchAsync("/api/v1.0/Artist/999", content);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mockArtistService.Verify(
            service => service.UpdateArtistAsync(999, It.IsAny<ArtistDto.UpdateArtistRequestDto>()),
            Times.Once);
    }
}