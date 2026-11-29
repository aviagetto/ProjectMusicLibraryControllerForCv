using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Services;

namespace ProjectMusicLibraryController.Tests.Services;

public class TrackControllerTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsAllTracks()
    {
        Mock<ITrackRepository> mockTrackRepository
            = new Mock<ITrackRepository>();
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        List<Track> tracks = new List<Track>()
        {
            new Track()
            {
                Id = 1,
                Title = "Fort wayne",
                Duration = new TimeSpan(0, 2, 50),
                TrackNumber = 3,
                AlbumId = 1,
                Album = new Album()
                {
                    Title = "Runaway"
                }
            },
            new Track()
            {
                Id = 2,
                Title = "nero forte",
                Duration = new TimeSpan(0, 4, 20),
                TrackNumber = 4,
                AlbumId = 2,
                Album = new Album()
                {
                    Title = "Rock"
                }
            }
        };
        mockTrackRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(tracks);
        var result = await service.GetAllTracksAsync();
        Assert.Equal(tracks.Count, result.Count);
        Assert.Equal("Fort wayne", result[0].Title);
        Assert.Equal("nero forte", result[1].Title);
        mockTrackRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_EmptyRepository_ReturnsEmptyCollection()
    {
        Mock<ITrackRepository> mockTrackRepository
            = new Mock<ITrackRepository>();
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        mockTrackRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Track>());
        Assert.Empty(await service.GetAllTracksAsync());
        mockTrackRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_TrackExists_ReturnsTrack()
    {
        Mock<ITrackRepository> mockTrackRepository
            = new Mock<ITrackRepository>();
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        Track track = new Track()
        {
            Id = 1,
            Title = "Fort wayne",
            Duration = new TimeSpan(0, 2, 50),
            TrackNumber = 3,
            AlbumId = 1,
            Album = new Album()
            {
                Title = "Runaway"
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.GetTrackAsync(1);
        Assert.NotNull(result);
        Assert.Equal(track.Title, result.Title);
        Assert.Equal(track.Duration, result.Duration);
        Assert.Equal(track.TrackNumber, result.TrackNumber);
        Assert.Equal(track.AlbumId, result.AlbumId);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_TrackDoesNotExist_ReturnsNull()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();

        TrackService service = new(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);

        mockTrackRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Track?)null);

        var result = await service.GetTrackAsync(999);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesNewTrack()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        var request = new TrackDto.TrackCreateRequestDTO()
        {
            Title = "Fort wayne",
            Duration = new TimeSpan(0, 2, 50),
            TrackNumber = 4,
            AlbumId = 1,
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album()
            {
                Id = 1,
                Title = "Runaway"
            });

        var result = await service.CreateTrackAsync(request);
        Assert.NotNull(result);
        Assert.Equal("Fort wayne", result.Title);
        Assert.Equal(new TimeSpan(0, 2, 50), result.Duration);
        Assert.Equal(4, result.TrackNumber);
        Assert.Equal(1, result.AlbumId);
        Assert.Equal("Runaway", result.AlbumTitle);
        mockTrackRepository
            .Verify(x => x.AddAsync(It.Is<Track>(t => t.Title == request.Title
                                                      && t.AlbumId == request.AlbumId
                                                      && t.TrackNumber == request.TrackNumber
                                                      && t.Duration == request.Duration)), Times.Once);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_AlbumDoesNotExist_ReturnsNull()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        mockAlbumRepository.Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Album?)null);
        var result = await service.CreateTrackAsync(new TrackDto.TrackCreateRequestDTO
        {
            AlbumId = 1
        });
        Assert.Null(result);
        mockTrackRepository
            .Verify(x => x.AddAsync(It.IsAny<Track>()), Times.Never);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateTracksAsync_ValidRequest_CreatesNewTracks()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        var request = new List<TrackDto.TrackCreateRequestDTO>()
        {
            new()
            {
                Title = "Fort wayne",
                Duration = new TimeSpan(0, 2, 50),
                TrackNumber = 4,
                AlbumId = 1
            },
            new()
            {
                Title = "Heart shaped box",
                Duration = new TimeSpan(0, 4, 41),
                TrackNumber = 5,
                AlbumId = 2
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetExistingAlbumTitlesAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new Dictionary<int, string>
            {
                { 1, "Runaway" },
                { 2, "In utero" }
            });
        var result = await service.CreateTracksAsync(request);
        Assert.NotNull(result);
        Assert.Equal(request.Count, result.Count);
        Assert.Equal("Fort wayne", result[0].Title);
        Assert.Equal("Heart shaped box", result[1].Title);
        Assert.Equal("In utero", result[1].AlbumTitle);
        Assert.Equal("Runaway", result[0].AlbumTitle);
        mockAlbumRepository.Verify(
            x => x.GetExistingAlbumTitlesAsync(It.Is<List<int>>(ids => ids.Count == 2
                                                                       && ids.Contains(1)
                                                                       && ids.Contains(2))),
            Times.Once);
        mockTrackRepository
            .Verify(x => x.AddRangeAsync(It.IsAny<List<Track>>()), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTracksAsync_AlbumDoesNotExist_ReturnsNull()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        var request = new List<TrackDto.TrackCreateRequestDTO>
        {
            new()
            {
                Title = "Test Track",
                AlbumId = 999,
                TrackNumber = 1,
                Duration = TimeSpan.FromMinutes(3)
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetExistingAlbumTitlesAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new Dictionary<int, string>());
        var result = await service.CreateTracksAsync(request);
        Assert.Null(result);
        mockTrackRepository
            .Verify(x => x.AddRangeAsync(It.IsAny<List<Track>>()), Times.Never);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateTracksAsync_MultipleTracksSameAlbum_ChecksAlbumOnce()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        var request = new List<TrackDto.TrackCreateRequestDTO>()
        {
            new()
            {
                Title = "Fort wayne",
                Duration = new TimeSpan(0, 2, 50),
                TrackNumber = 4,
                AlbumId = 1
            },
            new()
            {
                Title = "Heart shaped box",
                Duration = new TimeSpan(0, 4, 41),
                TrackNumber = 5,
                AlbumId = 1
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetExistingAlbumTitlesAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new Dictionary<int, string>
            {
                { 1, "Runaway" },
            });
        var result = await service.CreateTracksAsync(request);
        Assert.NotNull(result);
        Assert.Equal(request.Count, result.Count);
        Assert.Equal("Fort wayne", result[0].Title);
        Assert.Equal("Heart shaped box", result[1].Title);
        Assert.Equal("Runaway", result[1].AlbumTitle);
        mockAlbumRepository
            .Verify(x => x.GetExistingAlbumTitlesAsync(It.IsAny<List<int>>()), Times.Once);
        mockTrackRepository
            .Verify(x => x.AddRangeAsync(It.IsAny<List<Track>>()), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateTracksAsync_EmptyList_ReturnsEmptyCollection()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(mockTrackRepository.Object, mockAlbumRepository.Object);
        var request = new List<TrackDto.TrackCreateRequestDTO>();
        mockAlbumRepository
            .Setup(x => x.GetExistingAlbumTitlesAsync(It.IsAny<List<int>>()))
            .ReturnsAsync(new Dictionary<int, string>());
        var result = await service.CreateTracksAsync(request);
        Assert.Empty(result);
        mockTrackRepository
            .Verify(x => x.AddRangeAsync(It.IsAny<List<Track>>()), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NullRequest_ReturnsInvalidRequest()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();

        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);

        var result = await service.UpdateTrackAsync(1, null);

        Assert.Equal(TrackStatus.InvalidRequest, result.Status);

        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);

        mockTrackRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidId_ReturnsInvalidId()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        var result = await service.UpdateTrackAsync(-1, request);
        Assert.Equal(TrackStatus.InvalidId, result.Status);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_TrackDoesNotExist_ReturnsNotFound()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        var result = await service.UpdateTrackAsync(1, request);
        Assert.Equal(TrackStatus.NotFound, result.Status);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_EmptyRequest_ReturnsOkWithoutSaving()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto();
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Track());
        var result = await service.UpdateTrackAsync(1, request);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ValidTitle_UpdatesTitle()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Title = new Optional<string?>
            {
                IsSpecified = true,
                Value = "Title"
            }
        };
        var track = new Track
        {
            Title = "Old title",
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.Ok, result.Status);
        Assert.Equal("Title", track.Title);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_TitleSpecifiedAsNull_ReturnsInvalidTitle()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Title = new Optional<string?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Title = "Old title",
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTitle, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_EmptyTitle_ReturnsInvalidTitle()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "",
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Title = "",
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTitle, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_WhitespaceTitle_ReturnsInvalidTitle()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Title = new Optional<string?>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Title = " "
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTitle, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_AlbumIdSpecifiedAsNull_ReturnsInvalidAlbumId()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            AlbumId = new Optional<int?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                TrackNumber = 1
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidAlbumId, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_InvalidAlbumId_ReturnsInvalidAlbumId()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            AlbumId = new Optional<int?>
            {
                Value = -1,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                AlbumId = -1,
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidAlbumId, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_AlbumDoesNotExist_ReturnsAlbumNotFound()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            AlbumId = new Optional<int?>
            {
                Value = 999,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track());
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Album?)null);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.AlbumNotFound, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidAlbumId_UpdatesAlbumId()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            AlbumId = new Optional<int?>
            {
                Value = 2,
                IsSpecified = true
            },
        };
        var track = new Track
        {
            AlbumId = 1
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(2))
            .ReturnsAsync(new Album
            {
                Id = 2,
                Title = "New album"
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(2, track.AlbumId);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(2), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_TrackNumberSpecifiedAsNull_ReturnsInvalidTrackNumber()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            TrackNumber = new Optional<int?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Id = 1,
                Title = "",
                AlbumId = 1
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTrackNumber, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_TrackNumberBelowRange_ReturnsInvalidTrackNumber()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            TrackNumber = new Optional<int?>
            {
                Value = -1,
                IsSpecified = true
            }
        };
        Track track = new Track
        {
            TrackNumber = 5
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTrackNumber, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_TrackNumberAboveRange_ReturnsInvalidTrackNumber()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            TrackNumber = new Optional<int?>
            {
                Value = 1000,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                TrackNumber = 1000
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidTrackNumber, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidTrackNumber_UpdatesTrackNumber()
    {
        // Arrange
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();

        Track track = new Track
        {
            Id = 1,
            Title = "Title",
            TrackNumber = 3,
            AlbumId = 1
        };

        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);

        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { Id = 1 });

        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);

        var request = new TrackDto.UpdateTrackRequestDto
        {
            TrackNumber = new Optional<int?>
            {
                Value = 25,
                IsSpecified = true
            }
        };

        // Act
        var result = await service.UpdateTrackAsync(1, request);

        // Assert
        Assert.Equal(TrackStatus.Ok, result.Status);
        Assert.Equal(25, track.TrackNumber);

        mockTrackRepository.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ZeroDuration_ReturnsInvalidDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = TimeSpan.Zero,
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Duration = TimeSpan.Zero
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidDuration, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_NegativeDuration_ReturnsInvalidDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = new TimeSpan(0, -1, 2),
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Duration = new TimeSpan(0, -1, 2)
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidDuration, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DurationAboveOneHour_ReturnsInvalidDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = new TimeSpan(1, 0, 1),
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Track
            {
                Duration = new TimeSpan(1, 0, 1)
            });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.InvalidDuration, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ValidDuration_UpdatesDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        Track track = new Track()
        {
            Id = 1,
            Title = "Title",
            Duration = new TimeSpan(0, 3, 1)
        };

        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = new TimeSpan(0, 3, 20),
                IsSpecified = true
            }
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);

        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { Id = 1 });
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.Ok, result.Status);
        Assert.Equal(new TimeSpan(0, 3, 20), track.Duration);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_DurationSpecifiedAsNull_ClearsDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        Track track = new Track
        {
            Duration = new TimeSpan(0, 3, 20)
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(TrackStatus.Ok, result.Status);
        Assert.Null(track.Duration);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_TitleNotSpecified_KeepsOriginalTitle()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "title",
                IsSpecified = false
            }
        };
        Track track = new Track
        {
            Title = "Original Title"
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal("Original Title", track.Title);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_AlbumIdNotSpecified_KeepsOriginalAlbumId()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            AlbumId = new Optional<int?>
            {
                Value = 3,
                IsSpecified = false
            }
        };
        Track track = new Track
        {
            AlbumId = 1
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(1, track.AlbumId);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_TrackNumberNotSpecified_KeepsOriginalTrackNumber()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            TrackNumber = new Optional<int?>
            {
                Value = 3,
                IsSpecified = false
            }
        };
        Track track = new Track
        {
            TrackNumber = 1
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(1, track.TrackNumber);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DurationNotSpecified_KeepsOriginalDuration()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        var request = new TrackDto.UpdateTrackRequestDto
        {
            Duration = new Optional<TimeSpan?>
            {
                Value = new TimeSpan(0, 3, 20),
                IsSpecified = false
            }
        };
        Track track = new Track
        {
            Duration = new TimeSpan(0, 4, 40)
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.UpdateTrackAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(new TimeSpan(0, 4, 40), track.Duration);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_TrackExists_DeletesTrack()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        Track track = new Track
        {
            Id = 1,
            Title = "Title"
        };
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(track);
        var result = await service.DeleteTrackAsync(1);
        Assert.Equal(TrackStatus.Ok, result.Status);
        mockTrackRepository
            .Verify(x => x.Remove(track), Times.Once);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_TrackDoesNotExist_ReturnsNotFound()
    {
        Mock<ITrackRepository> mockTrackRepository = new();
        Mock<IAlbumRepository> mockAlbumRepository = new();
        TrackService service = new TrackService(
            mockTrackRepository.Object,
            mockAlbumRepository.Object);
        mockTrackRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Track?)null);
        var result = await service.DeleteTrackAsync(999);
        Assert.Equal(TrackStatus.NotFound, result.Status);
        mockTrackRepository
            .Verify(x => x.Remove(It.IsAny<Track>()), Times.Never);
        mockTrackRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }
    
}