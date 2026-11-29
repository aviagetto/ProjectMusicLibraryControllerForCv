using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Services;

namespace ProjectMusicLibraryController.Tests.Services;

public class AlbumServiceTests
{
    [Fact]
    public async Task GetAlbumAsync_AlbumExists_ReturnsAlbumDto()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        Album album = new Album
        {
            Id = 1,
            Title = "Test",
            ArtistId = 1,
            Artist = new Artist
            {
                Id = 1,
                Name = "Test Artist"
            },
            ReleaseDate = new DateTime(2000, 1, 1),
            Tracks =
            {
                new Track { Id = 1, Title = "TestTrack1" },
                new Track { Id = 2, Title = "TestTrack2" }
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.GetAlbumAsync(1);
        Assert.NotNull(result);
        Assert.Equal("Test", result.Title);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Artist", result.ArtistName);
        Assert.Equal(1, result.ArtistId);
        Assert.Equal(new DateTime(2000, 1, 1), result.ReleaseDate);
        Assert.Equal(2, result.Tracks.Count);
        Assert.Equal("TestTrack1", result.Tracks[0]);
        Assert.Equal("TestTrack2", result.Tracks[1]);
        mockArtistRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.Is<int>(id => id == 1)), Times.Once);
    }

    [Fact]
    public async Task GetAlbumAsync_AlbumDoesNotExist_ReturnsNull()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Album?)null);
        var result = await service.GetAlbumAsync(1);
        Assert.Null(result);
        mockArtistRepository.Verify(
            x => x.GetByIdAsync(It.IsAny<int>()),
            Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.Is<int>(id => id == 1)), Times.Once);
    }

    [Fact]
    public async Task GetAllAlbumsAsync_AlbumsExist_ReturnsAlbumDtos()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        List<Album> albums = new List<Album>
        {
            new Album
            {
                Id = 1,
                Title = "Test",
                ArtistId = 1,
                Artist = new Artist
                {
                    Id = 1,
                    Name = "Test Artist"
                },
                ReleaseDate = new DateTime(2000, 1, 1),
                Tracks =
                {
                    new Track { Id = 1, Title = "TestTrack1" },
                    new Track { Id = 2, Title = "TestTrack2" }
                }
            },
            new Album
            {
                Id = 2,
                Title = "Test2",
                ArtistId = 2,
                Artist = new Artist
                {
                    Id = 2,
                    Name = "Test Artist2"
                },
                ReleaseDate = new DateTime(2001, 6, 7),
                Tracks =
                {
                    new Track { Id = 1, Title = "TestTrack3" },
                    new Track { Id = 2, Title = "TestTrack4" }
                }
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(albums);
        var result = await service.GetAllAlbumsAsync();
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        Assert.Equal("Test", result[0].Title);
        Assert.Equal("Test Artist", result[0].ArtistName);
        Assert.Equal("Test Artist2", result[1].ArtistName);
        Assert.Equal("Test2", result[1].Title);
        Assert.Equal(2, result[1].Tracks.Count);
        Assert.Equal(2, result[0].Tracks.Count);
        Assert.Equal("TestTrack1", result[0].Tracks[0]);
        Assert.Equal("TestTrack2", result[0].Tracks[1]);
        Assert.Equal("TestTrack3", result[1].Tracks[0]);
        Assert.Equal("TestTrack4", result[1].Tracks[1]);
        mockAlbumRepository.Verify(x => x.GetAllAsync(), Times.Once);
        mockArtistRepository.Verify(x => x.GetAllAsync(), Times.Never);
    }

    [Fact]
    public async Task GetAllAlbumsAsync_NoAlbums_ReturnsEmptyList()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        mockAlbumRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Album>());
        var result = await service.GetAllAlbumsAsync();
        Assert.NotNull(result);
        Assert.Empty(result);
        mockAlbumRepository.Verify(x => x.GetAllAsync(), Times.Once);
        mockArtistRepository.Verify(x => x.GetAllAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAlbumAsync_ValidRequest_CreatesAlbum()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository =
            new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto()
        {
            ArtistId = 1,
            ReleaseDate = new DateTime(2000, 1, 1),
            Title = "Test",
        };
        Album savedAlbum = null!;
        Artist artist = new Artist { Id = 1, Name = "Test Artist" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(artist);
        mockAlbumRepository
            .Setup(x => x.AddAsync(It.IsAny<Album>()))
            .Callback<Album>(x =>
            {
                x.Id = 10;
                x.Artist = artist;
                savedAlbum = x;
            })
            .Returns(Task.CompletedTask);
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(10))
            .ReturnsAsync(() => savedAlbum);
        var result = await service.CreateAlbumAsync(request);
        Assert.NotNull(result);
        Assert.Equal("Test", result.Title);
        Assert.Equal(1, result.ArtistId);
        Assert.Equal(new DateTime(2000, 1, 1), result.ReleaseDate);
        Assert.Equal("Test Artist", result.ArtistName);
        Assert.NotNull(savedAlbum);
        Assert.Equal(request.Title, savedAlbum.Title);
        Assert.Equal(10, savedAlbum.Id);
        Assert.Equal(1, savedAlbum.ArtistId);
        Assert.Same(artist, savedAlbum.Artist);
        Assert.Equal(request.ReleaseDate, savedAlbum.ReleaseDate);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Once);
        mockAlbumRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
        mockAlbumRepository.Verify(x => x.GetByIdAsync(10), Times.Once);
    }

    [Fact]
    public async Task CreateAlbumAsync_NullRequest_ThrowsArgumentNullException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => service.CreateAlbumAsync(null));
        Assert.Equal("request", exception.ParamName);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Never);
    mockArtistRepository.Verify(x => x.GetAllAsync(), Times.Never);
    
    }

    [Fact]
    public async Task CreateAlbumAsync_NullTitle_ThrowsArgumentNullException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = null
        };
        var exception = await Assert.ThrowsAsync<ArgumentNullException>(() => service.CreateAlbumAsync(request));
        Assert.Equal("Title", exception.ParamName);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Never);
        mockArtistRepository.Verify(x => x.GetAllAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAlbumAsync_EmptyTitle_ThrowsArgumentException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = ""
        };
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAlbumAsync(request));
        Assert.Equal(null, exception.ParamName);
    }

    [Fact]
    public async Task CreateAlbumAsync_WhitespaceTitle_ThrowsArgumentException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
            { Title = "   " };
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAlbumAsync(request));
        Assert.Equal(null, exception.ParamName);
    }

    [Fact]
    public async Task CreateAlbumAsync_InvalidArtistId_ThrowsArgumentOutOfRangeException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = "Test",
            ArtistId = 0,
            ReleaseDate = new DateTime(2000, 1, 1)
        };
        var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateAlbumAsync(request));
        Assert.Equal("ArtistId", exception.ParamName);
    }

    [Fact]
    public async Task CreateAlbumAsync_ArtistDoesNotExist_ThrowsArgumentException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = "Test",
            ArtistId = 1,
            ReleaseDate = new DateTime(2000, 1, 1)
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync((Artist?)null);
        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAlbumAsync(request));
        Assert.Null(exception.ParamName);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Never);
    }

    [Fact]
    public async Task CreateAlbumAsync_ReleaseDateBefore1900_ThrowsArgumentOutOfRangeException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = "Test",
            ArtistId = 1,
            ReleaseDate = new DateTime(1899, 1, 1)
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Artist { Id = 1 });
        var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateAlbumAsync(request));
        Assert.Equal("ReleaseDate", exception.ParamName);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Never);
    }

    [Fact]
    public async Task CreateAlbumAsync_ReleaseDateAfterCurrentYear_ThrowsArgumentOutOfRangeException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = "Test",
            ArtistId = 1,
            ReleaseDate = DateTime.Now.AddYears(1)
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Artist { Id = 1 });
        var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.CreateAlbumAsync(request));
        Assert.Equal("ReleaseDate", exception.ParamName);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Never);
    }

    [Fact]
    public async Task CreateAlbumAsync_CreatedAlbumCannotBeRetrieved_ThrowsInvalidOperationException()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(
                mockAlbumRepository.Object,
                mockArtistRepository.Object);
        var request = new AlbumDto.CreateAlbumRequestDto
        {
            Title = "Test",
            ArtistId = 1,
            ReleaseDate = new DateTime(2000, 1, 1)
        };
        Artist artist = new Artist { Id = 1, Name = "Test" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(artist);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAlbumAsync(request));
        Assert.Equal("Created album could not be retrieved.", exception.Message);
        mockAlbumRepository.Verify(x => x.AddAsync(It.IsAny<Album>()), Times.Once);
        mockAlbumRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_NullRequest_ReturnsInvalidRequest()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var result = await service.UpdateAlbumAsync(1, null);
        Assert.Equal(AlbumStatus.InvalidRequest, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAlbumAsync_InvalidId_ReturnsInvalidId()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        var result = await service.UpdateAlbumAsync(-1, request);
        Assert.Equal(AlbumStatus.InvalidId, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAlbumAsync_AlbumDoesNotExist_ReturnsNotFound()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.Equal(AlbumStatus.NotFound, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_EmptyRequest_ReturnsOk()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto();
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Album());
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_TitleSpecifiedAsNull_ReturnsInvalidTitle()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { Title = "Old title" });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidTitle, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_EmptyTitle_ReturnsInvalidTitle()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "",
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { Title = "" });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidTitle, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_WhitespaceTitle_ReturnsInvalidTitle()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { Title = " " });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidTitle, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ReleaseDateBefore1900_ReturnsInvalidReleaseDate()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ReleaseDate = new Optional<DateTime?>
            {
                Value = new DateTime(1899, 1, 1),
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { ReleaseDate = new DateTime(1899, 1, 1) });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidReleaseDate, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ReleaseDateAfterToday_ReturnsInvalidReleaseDate()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ReleaseDate = new Optional<DateTime?>
            {
                Value = DateTime.Today.AddYears(1),
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { ReleaseDate = DateTime.Today.AddYears(1) });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidReleaseDate, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ArtistIdSpecifiedAsNull_ReturnsInvalidArtistId()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ArtistId = new Optional<int?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { ArtistId = null });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidArtistId, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_InvalidArtistId_ReturnsInvalidArtistId()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ArtistId = new Optional<int?>
            {
                Value = -1,
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album { ArtistId = -1 });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.InvalidArtistId, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ArtistDoesNotExist_ReturnsArtistNotFound()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ArtistId = new Optional<int?>
            {
                Value = 999,
                IsSpecified = true
            }
        };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Album());
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Artist?)null);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.ArtistNotFound, result.Status);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ValidTitle_UpdatesTitle()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "Title",
                IsSpecified = true
            }
        };
        var album = new Album { Title = "Old Title" };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal("Title", album.Title);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ValidArtistId_UpdatesArtistId()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ArtistId = new Optional<int?>
            {
                Value = 2,
                IsSpecified = true
            }
        };
        var album = new Album { ArtistId = 1 };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(2))
            .ReturnsAsync(new Artist { Id = 2 });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal(2, album.ArtistId);
        mockArtistRepository.Verify(x => x.GetByIdAsync(2), Times.Once);
        mockAlbumRepository.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ValidReleaseDate_UpdatesReleaseDate()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ReleaseDate = new Optional<DateTime?>
            {
                Value = new DateTime(2000, 1, 1),
                IsSpecified = true
            }
        };
        var album = new Album { ReleaseDate = new DateTime(1990, 5, 1) };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal(new DateTime(2000, 1, 1), album.ReleaseDate);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_TitleNotSpecified_KeepsOriginalTitle()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "Title",
                IsSpecified = false
            }
        };
        var album = new Album { Title = "Old Title" };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal("Old Title", album.Title);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ArtistIdNotSpecified_KeepsOriginalArtistId()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ArtistId = new Optional<int?>
            {
                Value = 2,
                IsSpecified = false
            }
        };
        var album = new Album { ArtistId = 1 };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal(1, album.ArtistId);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ReleaseDateNotSpecified_KeepsOriginalReleaseDate()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ReleaseDate = new Optional<DateTime?>
            {
                Value = new DateTime(2000, 1, 1),
                IsSpecified = false
            }
        };
        var album = new Album { ReleaseDate = new DateTime(1990, 5, 1) };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal(new DateTime(1990, 5, 1), album.ReleaseDate);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ValidRequest_UpdatesMultipleFields()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            Title = new Optional<string?>
            {
                Value = "Title",
                IsSpecified = true
            },
            ArtistId = new Optional<int?>
            {
                Value = 2,
                IsSpecified = true
            },
            ReleaseDate = new Optional<DateTime?>
            {
                Value = new DateTime(2000, 1, 1),
                IsSpecified = true
            }
        };
        var album = new Album { Title = "Old Title", ArtistId = 1, ReleaseDate = new DateTime(1990, 5, 1) };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(2))
            .ReturnsAsync(new Artist { Id = 1 });
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Equal(2, album.ArtistId);
        Assert.Equal("Title", album.Title);
        Assert.Equal(new DateTime(2000, 1, 1), album.ReleaseDate);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateAlbumAsync_ReleaseDateSpecifiedAsNull_ClearsReleaseDate()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service
            = new AlbumService(mockAlbumRepository.Object, mockArtistRepository.Object);
        var request = new AlbumDto.UpdateAlbumRequestDto
        {
            ReleaseDate = new Optional<DateTime?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        var album = new Album { ReleaseDate = new DateTime(1990, 5, 1) };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.UpdateAlbumAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        Assert.Null(album.ReleaseDate);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteAlbumAsync_InvalidId_ReturnsInvalidId(int id)
    {
        var mockAlbumRepository = new Mock<IAlbumRepository>();
        var mockArtistRepository = new Mock<IArtistRepository>();

        var service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);

        var result = await service.DeleteAlbumAsync(id);

        Assert.Equal(AlbumStatus.InvalidId, result.Status);

        mockAlbumRepository.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>()),
            Times.Never);

        mockAlbumRepository.Verify(
            repository => repository.Remove(It.IsAny<Album>()),
            Times.Never);

        mockAlbumRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAlbumAsync_AlbumDoesNotExist_ReturnsNotFound()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Album?)null);
        var result = await service.DeleteAlbumAsync(999);
        Assert.Equal(AlbumStatus.NotFound, result.Status);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
        mockAlbumRepository
            .Verify(x => x.Remove(It.IsAny<Album>()), Times.Never);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task DeleteAlbumAsync_AlbumExists_DeletesAlbum()
    {
        Mock<IAlbumRepository> mockAlbumRepository
            = new Mock<IAlbumRepository>();
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        AlbumService service = new AlbumService(
            mockAlbumRepository.Object,
            mockArtistRepository.Object);
        var album = new Album { Id = 1, Title = "Title" };
        mockAlbumRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(album);
        var result = await service.DeleteAlbumAsync(1);
        Assert.Equal(AlbumStatus.Ok, result.Status);
        mockAlbumRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.Remove(It.IsAny<Album>()), Times.Once);
        mockAlbumRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}