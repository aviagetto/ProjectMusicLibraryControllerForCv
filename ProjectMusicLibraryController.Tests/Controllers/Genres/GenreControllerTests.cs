using Microsoft.AspNetCore.Mvc;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Tests.Controllers;

public class GenreControllerTests
{
    [Fact]
    public async Task UpdateGenre_Ok_ReturnsNoContent()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(26, request))
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        var result = await controller.UpdateGenre(26, request);
        Assert.IsType<NoContentResult>(result);
        mockGenreService.Verify(
            service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateGenre_GenreNotFound_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(26, request))
            .ReturnsAsync(new GenreResult(GenreStatus.NotFound));
        var result = await controller.UpdateGenre(26, request);
        Assert.IsType<NotFoundObjectResult>(result);
        mockGenreService.Verify(
            service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateGenre_InvalidName_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(26, request))
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidName));
        var result = await controller.UpdateGenre(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
        mockGenreService.Verify(
            service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateGenre_InvalidRequestResult_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(26, request))
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidRequest));
        var result = await controller.UpdateGenre(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
        mockGenreService.Verify(
            service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateGenre_InvalidIdResult_ReturnsBadRequest()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(service => service.UpdateGenreAsync(26, request))
            .ReturnsAsync(new GenreResult(GenreStatus.InvalidId));
        var result = await controller.UpdateGenre(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
        mockGenreService.Verify(
            service => service.UpdateGenreAsync(
                1,
                It.IsAny<GenreDto.GenreUpdateRequestDto>()),
            Times.Never);
    }

    [Fact]
    public async Task GetGenre_Exists_ReturnsOk()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreResponseDTO(1, "Rock", 3);
        mockGenreService
            .Setup(service => service.GetGenreAsync(1))
            .ReturnsAsync(request);
        var result = await controller.GetGenre(1);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedGenre
            = Assert.IsType<GenreDto.GenreResponseDTO>(ok.Value);
        Assert.Equal(1, returnedGenre.Id);
        Assert.Equal("Rock", returnedGenre.Name);
        mockGenreService
            .Verify(service => service.GetGenreAsync(1),
                Times.Once);
    }

    [Fact]
    public async Task GetGenre_NotFound_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);

        mockGenreService
            .Setup(service => service.GetGenreAsync(26))
            .ReturnsAsync((GenreDto.GenreResponseDTO?)null);

        var result = await controller.GetGenre(26);

        Assert.IsType<NotFoundObjectResult>(result.Result);

        mockGenreService
            .Verify(
                service => service.GetGenreAsync(26),
                Times.Once);
    }

    [Fact]
    public async Task GetGenres_ReturnsList()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        List<GenreDto.GenreResponseDTO> genres = new List<GenreDto.GenreResponseDTO>
        {
            new GenreDto.GenreResponseDTO(1, "Rock", 3),
        };
        mockGenreService
            .Setup(service => service.GetAllGenresAsync())
            .ReturnsAsync(genres);
        var result = await controller.GetGenres();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedGenres =
            Assert.IsType<List<GenreDto.GenreResponseDTO>>(ok.Value);
        Assert.NotEmpty(returnedGenres);
        Assert.Single(returnedGenres);
        Assert.Equal(1, returnedGenres[0].Id);
        Assert.Equal("Rock", returnedGenres[0].Name);
        mockGenreService.Verify(
            service => service.GetAllGenresAsync(),
            Times.Once);
    }


    [Fact]
    public async Task CreateGenre_ValidRequest_ReturnsCreated()
    {
        var mockGenreService = new Mock<IGenreService>();
        var request = new GenreDto.GenreCreateRequestDTO();
        var expectedGenre = new GenreDto.GenreResponseDTO(1, "Rock", 3);

        mockGenreService
            .Setup(service => service.CreateGenreAsync(request))
            .ReturnsAsync(expectedGenre);

        var controller = new GenreController(mockGenreService.Object);

        var result = await controller.CreateGenre(request);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(GenreController.GetGenre), created.ActionName);
        Assert.Equal(201, created.StatusCode);
        mockGenreService.Verify(
            service => service.CreateGenreAsync(request),
            Times.Once);
    }
    [Fact]
    public async Task DeleteGenre_Exists_ReturnsNoContent()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        mockGenreService
            .Setup(service => service.DeleteGenreAsync(26))
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        var result = await controller.DeleteGenre(26);
        Assert.IsType<NoContentResult>(result);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(26),
            Times.Once);
    }

    [Fact]
    public async Task DeleteGenre_NotFound_ReturnsNotFound()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        mockGenreService
            .Setup(service => service.DeleteGenreAsync(26))
            .ReturnsAsync(new GenreResult(GenreStatus.NotFound));
        var result = await controller.DeleteGenre(26);
        Assert.IsType<NotFoundObjectResult>(result);
        mockGenreService.Verify(
            service => service.DeleteGenreAsync(26),
            Times.Once);
    }


    [Fact]
    public async Task UpdateGenre_PassesCorrectIdAndRequestToService()
    {
        var mockGenreService = new Mock<IGenreService>();
        var controller = new GenreController(mockGenreService.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        mockGenreService
            .Setup(x => x.UpdateGenreAsync(1, request))
            .ReturnsAsync(new GenreResult(GenreStatus.Ok));
        var result = await controller.UpdateGenre(1, request);
        Assert.IsType<NoContentResult>(result);
        mockGenreService
            .Verify(service => service.UpdateGenreAsync(1, request), Times.Once);
    }
}