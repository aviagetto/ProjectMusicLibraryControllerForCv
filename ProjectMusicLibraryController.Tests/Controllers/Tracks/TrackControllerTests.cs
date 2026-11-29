using Microsoft.AspNetCore.Mvc;
using Moq;
using ProjectMusicLibraryController.Controllers;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.Tests.Controllers;

public class TrackControllerTests
{
    [Fact]
    public async Task UpdateTrack_Ok_ReturnsNoContent()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<NoContentResult>(result);
        mockTrackService
            .Verify(service => service.UpdateTrackAsync(26, request), Times.Once);
    }

    [Fact]
    public async Task UpdateTrack_TrackNotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.NotFound));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<NotFoundObjectResult>(result);
        mockTrackService
            .Verify(service => service.UpdateTrackAsync(26, request), Times.Once);
        
    }

    [Fact]
    public async Task UpdateTrack_InvalidRequestResult_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidRequest));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
        mockTrackService
            .Verify(service => service.UpdateTrackAsync(26, request), Times.Once);
    }

    [Fact]
    public async Task UpdateTrack_InvalidIdResult_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidId));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTrack_InvalidTitle_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidTitle));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTrack_InvalidAlbumId_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidAlbumId));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTrack_AlbumNotFound_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.AlbumNotFound));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTrack_InvalidTrackNumber_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidTrackNumber));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task UpdateTrack_InvalidDuration_ReturnsBadRequest()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(26, request))
            .ReturnsAsync(new TrackResult(TrackStatus.InvalidDuration));
        var result = await controller.UpdateTrack(26, request);
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task GetTrack_Exists_ReturnsOk()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.TrackResponseDTO(1, "Fort wayne", new TimeSpan(0, 3, 40), 2, 1, "Runaway");
        mockTrackService
            .Setup(service => service.GetTrackAsync(1))
            .ReturnsAsync(request);
        var result = await controller.GetTrack(1);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTrack
            = Assert.IsType<TrackDto.TrackResponseDTO>(ok.Value);
        Assert.Equal(1, returnedTrack.Id);
        Assert.Equal("Fort wayne", returnedTrack.Title);
        Assert.Equal(new TimeSpan(0, 3, 40), returnedTrack.Duration);
        mockTrackService
            .Verify(service => service.GetTrackAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetTrack_NotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);

        mockTrackService
            .Setup(service => service.GetTrackAsync(999))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);

        var result = await controller.GetTrack(999);

        Assert.IsType<NotFoundObjectResult>(result.Result);

        mockTrackService
            .Verify(service => service.GetTrackAsync(999),
                Times.Once);
    }

    [Fact]
    public async Task GetTracks_ReturnsList()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        List<TrackDto.TrackResponseDTO> tracks = new List<TrackDto.TrackResponseDTO>
        {
            new TrackDto.TrackResponseDTO(1, "Fort wayne", new TimeSpan(0, 3, 40), 2, 1, "Runaway")
        };
        mockTrackService
            .Setup(x => x.GetAllTracksAsync())
            .ReturnsAsync(tracks);
        var result = await controller.GetTracks();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTracks =
            Assert.IsType<List<TrackDto.TrackResponseDTO>>(ok.Value);
        Assert.NotEmpty(returnedTracks);
        Assert.Single(returnedTracks);
        Assert.Equal(1, returnedTracks[0].Id);
        Assert.Equal("Fort wayne", returnedTracks[0].Title);
        mockTrackService
            .Verify(service => service.GetAllTracksAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTrack_ValidRequest_ReturnsCreated()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Duration = new TimeSpan(0, 3, 40),
            Title = "Fort wayne",
            TrackNumber = 1
        };
        mockTrackService
            .Setup(service => service.CreateTrackAsync(request))
            .ReturnsAsync(new TrackDto.TrackResponseDTO(1, "Fort wayne", new TimeSpan(0, 3, 40), 2, 1, "Runaway"));
        
        var result = await controller.CreateTrack(request);
        
        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, created.StatusCode);
        Assert.Equal(nameof(TrackController.GetTrack), created.ActionName);
        Assert.Equal(1, created.RouteValues["id"]);
        
    }

    [Fact]
    public async Task CreateTrack_AlbumNotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);

        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1,
            Duration = new TimeSpan(0, 3, 40)
        };

        mockTrackService
            .Setup(service => service.CreateTrackAsync(request))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);

        var result = await controller.CreateTrack(request);

        Assert.IsType<NotFoundObjectResult>(result);
        mockTrackService
            .Verify(service => service.CreateTrackAsync(request), Times.Once);
    }

    [Fact]
    public async Task DeleteTrack_Exists_ReturnsNoContent()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        mockTrackService
            .Setup(service => service.DeleteTrackAsync(1))
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        var result = await controller.DeleteTrack(1);
        Assert.IsType<NoContentResult>(result);
        mockTrackService
            .Verify(service => service.DeleteTrackAsync(1), Times.Once);
    }
    [Fact]
    public async Task DeleteTrack_NotFound_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        mockTrackService
            .Setup(service => service.DeleteTrackAsync(1))
            .ReturnsAsync(new TrackResult(TrackStatus.NotFound));
        var result = await controller.DeleteTrack(1);
        Assert.IsType<NotFoundObjectResult>(result);
        mockTrackService
            .Verify(service => service.DeleteTrackAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetTracks_NoTracks_ReturnsEmptyList()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        mockTrackService
            .Setup(service => service.GetAllTracksAsync())
            .ReturnsAsync(new List<TrackDto.TrackResponseDTO>());
        var result = await controller.GetTracks();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var returnedTracks = Assert.IsType<List<TrackDto.TrackResponseDTO>>(ok.Value);
        Assert.Empty(returnedTracks);
        mockTrackService
            .Verify(service => service.GetAllTracksAsync(), Times.Once);
    }
    

    [Fact]
    public async Task CreateTrack_InvalidAlbumId_ReturnsNotFound()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);

        var request = new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = -1,
            Title = "Runaway",
            Duration = new TimeSpan(0, 3, 40),
            TrackNumber = 1
        };

        mockTrackService
            .Setup(service => service.CreateTrackAsync(request))
            .ReturnsAsync((TrackDto.TrackResponseDTO?)null);
        var result = await controller.CreateTrack(request);
        Assert.IsType<NotFoundObjectResult>(result);
        mockTrackService
            .Verify(service => service.CreateTrackAsync(request), Times.Once);
    }

    [Fact]
    public async Task UpdateTrack_TitleIsSpecified_PassesCorrectValueToService()
    {
        var mockTrackService = new Mock<ITrackService>();
        var controller = new TrackController(mockTrackService.Object);
        var request = new TrackDto.UpdateTrackRequestDto()
        {
            Title = new Optional<string?>
            {
                IsSpecified = true,
                Value = "Fort wayne"
            }
        };
        mockTrackService
            .Setup(service => service.UpdateTrackAsync(It.IsAny<int>(), request))
            .ReturnsAsync(new TrackResult(TrackStatus.Ok));
        var result = await controller.UpdateTrack(1, request);
        Assert.IsType<NoContentResult>(result);
        mockTrackService
            .Verify(service => service.UpdateTrackAsync(1, request), Times.Once);
        
    }
}