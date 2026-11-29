using System.Net;
using System.Net.Http.Json;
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

public class ArtistCreateIntegrationTests
{
    [Fact]
    public async Task CreateArtist_AdminRole_ReturnsCreated()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()))
            .ReturnsAsync(new ArtistDto.ArtistResponseDto(
                7,
                "Radiohead",
                "UK",
                new List<string>()));
        using var content = new StringContent(
            """{"name": "Radiohead", "country":"USA"}""",
            Encoding.UTF8,
            "application/json"
        );
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, role: "Admin");
        using var client = factory.CreateClient();
        var response = await client.PostAsync("/api/v1.0/Artist", content);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateArtist_UserRole_ReturnsForbidden()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, role: "User");
        using var client = factory.CreateClient();
        var response = await client.PostAsync("/api/v1.0/Artist", null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateArtist_Unauthenticated_ReturnsUnauthorized()
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        }, isAuthenticated: false);
        using var client = factory.CreateClient();
        var response = await client.PostAsync("/api/v1.0/Artist", null);
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateArtist_MissingName_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()))
            .ReturnsAsync(new ArtistDto.ArtistResponseDto(
                7,
                "",
                "UK",
                new List<string>()));
        using var content = new StringContent(
            """{ "country":"USA"}""",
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
        var response = await client.PostAsync("/api/v1.0/Artist", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateArtist_MissingCountry_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        mockArtistService
            .Setup(service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()))
            .ReturnsAsync(new ArtistDto.ArtistResponseDto(
                7,
                "Radiohead",
                "",
                new List<string>()));
        using var content = new StringContent(
            """{"name":"Radiohead"}""",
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
        var response = await client.PostAsync("/api/v1.0/Artist", content);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("RadioheadRadioheadRadioheadRadioheadRadioheadRadioheadRadiohead")]
    public async Task CreateArtist_InvalidName_ReturnsBadRequest(string name)
    {
        var mockArtistService = new Mock<IArtistService>();

        await using var factory = new TestApiFactory(services =>
        {
            services.RemoveAll<IArtistService>();
            services.AddScoped(_ => mockArtistService.Object);
        });

        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Artist",
            new { name, country = "UK" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("RadioheadRadioheadRadioheadRadioheadRadioheadRadioheadRadioheadRadiohead")]
    public async Task CreateArtist_InvalidCountryFieldLength_ReturnsBadRequest(string? country)
    {
        var mockArtistService = new Mock<IArtistService>();
        await using var factory = new TestApiFactory(services =>
            {
                services.RemoveAll<IArtistService>();
                services.AddScoped(_ => mockArtistService.Object);
            }
        );
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v1.0/Artist",
            new {name ="Radiohead", country});
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        mockArtistService.Verify(
            service => service.CreateArtistAsync(
                It.IsAny<ArtistDto.CreateArtistRequestDto>()),
            Times.Never);
    }
}