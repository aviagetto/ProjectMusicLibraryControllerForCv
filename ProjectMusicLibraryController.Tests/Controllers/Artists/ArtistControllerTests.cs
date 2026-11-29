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

public class ArtistControllerTests
{
    [Fact]
    public async Task UpdateArtist_Ok_ReturnsNoContent()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateArtist_ArtistNotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.NotFound));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateArtist_InvalidRequestResult_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidRequest));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateArtist_InvalidIdResult_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidId));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateArtist_InvalidName_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidName));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateArtist_InvalidCountry_ReturnsBadRequest()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistService
            .Setup(service => service.UpdateArtistAsync(26, request))
            .ReturnsAsync(new ArtistResult(ArtistStatus.InvalidCountry));
        var result = await controller.UpdateArtist(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetArtist_Exists_ReturnsArtist()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var artist = new ArtistDto.ArtistResponseDto(7, "Deftones", "USA", new List<string>());
        mockArtistService
            .Setup(service => service.GetArtistAsync(7))
            .ReturnsAsync(artist);
        var result = await controller.GetArtist(7);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedArtist =
            Assert.IsType<ArtistDto.ArtistResponseDto>(ok.Value);

        Assert.Equal(artist.Id, returnedArtist.Id);
        Assert.Equal(artist.Name, returnedArtist.Name);
        mockArtistService
            .Verify(
                service => service.GetArtistAsync(7),
                Times.Once);
    }

    [Fact]
    public async Task GetArtist_NotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);

        mockArtistService
            .Setup(service => service.GetArtistAsync(27))
            .ReturnsAsync((ArtistDto.ArtistResponseDto?)null);

        var result = await controller.GetArtist(27);

        Assert.IsType<NotFoundObjectResult>(result.Result);

        mockArtistService.Verify(
            service => service.GetArtistAsync(27),
            Times.Once);
    }

    [Fact]
    public async Task GetArtists_HasArtists_ReturnsList()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        List<ArtistDto.ArtistResponseDto> artists = new List<ArtistDto.ArtistResponseDto>
        {
            new ArtistDto.ArtistResponseDto(7, "Deftones", "USA", new List<string>())
        };
        mockArtistService
            .Setup(service => service.GetArtistsAsync())
            .ReturnsAsync(artists);
        var result = await controller.GetArtists();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedArtists =
            Assert.IsType<List<ArtistDto.ArtistResponseDto>>(ok.Value);
        Assert.NotEmpty(returnedArtists);
        Assert.Single(returnedArtists);
        Assert.Equal(7, returnedArtists[0].Id);
        Assert.Equal("Deftones", returnedArtists[0].Name);
        mockArtistService
            .Verify(x => x.GetArtistsAsync(), Times.Once);
    }

    [Fact]
    public async Task GetArtists_NoArtists_ReturnsEmptyList()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        mockArtistService
            .Setup(service => service.GetArtistsAsync())
            .ReturnsAsync(new List<ArtistDto.ArtistResponseDto>());
        var result = await controller.GetArtists();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var artists = Assert.IsType<List<ArtistDto.ArtistResponseDto>>(ok.Value);
        Assert.Empty(artists);
        mockArtistService
            .Verify(x => x.GetArtistsAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateArtist_ValidRequest_ReturnsCreated()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        var request = new ArtistDto.CreateArtistRequestDto
        {
            Name = "Radiohead",
            Country = "UK"
        };

        mockArtistService
            .Setup(service => service.CreateArtistAsync(request))
            .ReturnsAsync(new ArtistDto.ArtistResponseDto(
                7,
                "Radiohead",
                "UK",
                new List<string>()));

        var result = await controller.CreateArtist(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal(nameof(ArtistController.GetArtist), created.ActionName);
        Assert.Equal(7, created.RouteValues["id"]);
    }

    [Fact]
    public async Task DeleteArtist_Exists_ReturnsNoContent()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        mockArtistService
            .Setup(service => service.DeleteArtistAsync(27))
            .ReturnsAsync(new ArtistResult(ArtistStatus.Ok));
        var result = await controller.DeleteArtist(27);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteArtist_NotFound_ReturnsNotFound()
    {
        var mockArtistService = new Mock<IArtistService>();
        var controller = new ArtistController(mockArtistService.Object);
        mockArtistService
            .Setup(service => service.DeleteArtistAsync(27))
            .ReturnsAsync(new ArtistResult(ArtistStatus.NotFound));
        var result = await controller.DeleteArtist(27);
        Assert.IsType<NotFoundObjectResult>(result);
    }
    
}