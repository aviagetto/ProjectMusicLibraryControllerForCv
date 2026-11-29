using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Tests.ApiFactories;


namespace ProjectMusicLibraryController.Tests.Controllers;

public class AlbumControllerTests
{
    [Fact]
    public async Task UpdateAlbum_InvalidArtistIdResult_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();

        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(7, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidArtistId));

        var result = await controller.UpdateAlbum(7, request);

        Assert.IsType<BadRequestObjectResult>(result);
    }


    [Fact]
    public async Task UpdateAlbum_AlbumNotFound_ReturnsNotFound()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(999, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.NotFound));
        var result = await controller.UpdateAlbum(999, request);
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_Ok_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(26, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        var result = await controller.UpdateAlbum(26, request);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_InvalidTitle_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(26, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidTitle));
        var result = await controller.UpdateAlbum(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_InvalidReleaseDate_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(26, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidReleaseDate));
        var result = await controller.UpdateAlbum(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_ArtistNotFound_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(26, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.ArtistNotFound));
        var result = await controller.UpdateAlbum(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_InvalidId_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        var albumId = -1;

        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(albumId, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidId));

        var result = await controller.UpdateAlbum(albumId, request);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateAlbum_InvalidRequestResult_ReturnsBadRequest()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumService
            .Setup(service => service.UpdateAlbumAsync(26, request))
            .ReturnsAsync(new AlbumResult(AlbumStatus.InvalidRequest));
        var result = await controller.UpdateAlbum(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetAlbum_Exists_ReturnsAlbum()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var album = new AlbumDto.AlbumResponseDto(1, "Runaway", "Scrim", new List<string>(), new DateTime(2026, 5, 25),
            2);
        mockAlbumService
            .Setup(service => service.GetAlbumAsync(1))
            .ReturnsAsync(album);
        var result = await controller.GetAlbum(1);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedAlbum =
            Assert.IsType<AlbumDto.AlbumResponseDto>(ok.Value);

        Assert.Equal(album.Id, returnedAlbum.Id);
        Assert.Equal(album.Title, returnedAlbum.Title);

        mockAlbumService.Verify(
            service => service.GetAlbumAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task GetAlbum_NotFound_ReturnsNotFound()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);

        mockAlbumService
            .Setup(service => service.GetAlbumAsync(1))
            .ReturnsAsync((AlbumDto.AlbumResponseDto?)null);

        var result = await controller.GetAlbum(1);
        Assert.IsType<NotFoundObjectResult>(result.Result);
        mockAlbumService.Verify(
            service => service.GetAlbumAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task GetAlbums_HasAlbums_ReturnsList()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        List<AlbumDto.AlbumResponseDto> albums = new List<AlbumDto.AlbumResponseDto>
        {
            new AlbumDto.AlbumResponseDto(1, "Runaway", "Scrim", new List<string>(), new DateTime(2026, 5, 25), 2)
        };
        mockAlbumService
            .Setup(x => x.GetAllAlbumsAsync())
            .ReturnsAsync(albums);
        var result = await controller.GetAlbums();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedAlbums = Assert.IsType<List<AlbumDto.AlbumResponseDto>>(ok.Value);
        Assert.NotEmpty(returnedAlbums);
        Assert.Single(returnedAlbums);
        Assert.Equal(1, returnedAlbums[0].Id);
        Assert.Equal("Runaway", returnedAlbums[0].Title);
        mockAlbumService.Verify(
            service => service.GetAllAlbumsAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetAlbums_NoAlbums_ReturnsEmptyList()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);

        mockAlbumService
            .Setup(x => x.GetAllAlbumsAsync())
            .ReturnsAsync(new List<AlbumDto.AlbumResponseDto>());

        var result = await controller.GetAlbums();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var albums = Assert.IsType<List<AlbumDto.AlbumResponseDto>>(ok.Value);

        Assert.Empty(albums);
    }

    [Fact]
    public async Task CreateAlbum_ValidRequest_ReturnsCreated()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            ArtistId = 1,
            Title = "Runaway",
            ReleaseDate = new DateTime(2026, 5, 25)
        };
        mockAlbumService
            .Setup(service => service.CreateAlbumAsync(request))
            .ReturnsAsync(new AlbumDto.AlbumResponseDto
            (
                1,
                "Runaway",
                "Scrim",
                new List<string>(),
                new DateTime(2026, 5, 25),
                1
            ));
        var result = await controller.CreateAlbum(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal(nameof(AlbumController.GetAlbum), created.ActionName);
        Assert.Equal(1, created.RouteValues?["id"]);
        mockAlbumService.Verify(
            service => service.CreateAlbumAsync(request),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAlbum_Exists_ReturnsNoContent()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        mockAlbumService
            .Setup(service => service.DeleteAlbumAsync(1))
            .ReturnsAsync(new AlbumResult(AlbumStatus.Ok));
        var result = await controller.DeleteAlbum(1);
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteAlbum_NotFound_ReturnsNotFound()
    {
        var mockAlbumService = new Mock<IAlbumService>();
        var controller = new AlbumController(mockAlbumService.Object);
        mockAlbumService
            .Setup(service => service.DeleteAlbumAsync(1))
            .ReturnsAsync(new AlbumResult(AlbumStatus.NotFound));
        var result = await controller.DeleteAlbum(1);
        Assert.IsType<NotFoundObjectResult>(result);
    }
}