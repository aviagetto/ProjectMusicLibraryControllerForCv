using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using Moq;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Services;

namespace ProjectMusicLibraryController.Tests.Services;

public class ArtistServiceTests
{
    [Fact]
    public async Task GetArtistAsync_ArtistExists_ReturnsArtistDto()
    {
        Mock<IArtistRepository> mockArtistRepository = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        Artist artist = new Artist
        {
            Id = 1,
            Name = "Test",
            Country = "TestCountry",
            Albums = new List<Album>
            {
                new Album { Id = 2, Title = "Test1", ArtistId = 1, ReleaseDate = new DateTime(2000, 3, 1) },
                new Album { Id = 1, Title = "Test2", ArtistId = 1, ReleaseDate = new DateTime(1999, 5, 20) },
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(artist);
        var result = await service.GetArtistAsync(1);
        Assert.NotNull(result);
        Assert.Equal("Test", result.Name);
        Assert.Equal("TestCountry", result.Country);
        Assert.Equal(2, result.Albums.Count);
        Assert.Equal("Test1", result.Albums[0]);
        Assert.Equal("Test2", result.Albums[1]);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetArtistAsync_ArtistDoesNotExist_ReturnsNull()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Artist?)null);
        var result = await service.GetArtistAsync(1);
        Assert.Null(result);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.Is<int>(id => id == 1)), Times.Once);
    }

    [Fact]
    public async Task GetArtistsAsync_ArtistsExist_ReturnsArtistDtos()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        List<Artist> artists = new List<Artist>
        {
            new Artist
            {
                Id = 1, Name = "TestArtist1", Country = "TestCountry1", Albums =
                    new List<Album>
                    {
                        new Album
                        {
                            Id = 2, Title = "TestAlbum1", ArtistId = 1, ReleaseDate = new DateTime(2000, 3, 1)
                        },
                        new Album
                        {
                            Id = 1, Title = "TestAlbum2", ArtistId = 1, ReleaseDate = new DateTime(1999, 5, 20)
                        },
                    },
            },
            new Artist
            {
                Id = 2, Name = "TestArtist2", Country = "TestCountry2", Albums =
                    new List<Album>
                    {
                        new Album
                        {
                            Id = 3, Title = "TestAlbum3", ArtistId = 2, ReleaseDate = new DateTime(2000, 3, 1)
                        },
                    }
            }
        };
        mockArtistRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(artists);
        var result = await service.GetArtistsAsync();
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("TestArtist1", result[0].Name);
        Assert.Equal("TestArtist2", result[1].Name);
        Assert.Equal("TestCountry1", result[0].Country);
        Assert.Equal("TestCountry2", result[1].Country);
        Assert.Equal(2, result[0].Albums.Count);
        Assert.NotEmpty(result[1].Albums);
        Assert.Equal("TestAlbum1", result[0].Albums[0]);
        Assert.Equal("TestAlbum2", result[0].Albums[1]);
        Assert.Equal("TestAlbum3", result[1].Albums[0]);
        mockArtistRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetArtistsAsync_NoArtists_ReturnsEmptyList()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        mockArtistRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Artist>());
        var result = await service.GetArtistsAsync();
        Assert.NotNull(result);
        Assert.Empty(result);
        mockArtistRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateArtistAsync_ValidRequest_CreatesArtist()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.CreateArtistRequestDto
        {
            Name = "TestArtist1",
            Country = "TestCountry1",
        };
        Artist savedArtist = null!;
        mockArtistRepository
            .Setup(x => x.AddAsync(It.IsAny<Artist>()))
            .Callback<Artist>(x =>
            {
                savedArtist = x;
                x.Id = 10;
            });
        var result = await service.CreateArtistAsync(request);
        Assert.NotNull(result);
        Assert.Equal("TestArtist1", result.Name);
        Assert.Equal("TestCountry1", result.Country);
        mockArtistRepository
            .Verify(x => x.AddAsync(It.Is<Artist>(x =>
                x.Name == "TestArtist1"
                && x.Country == "TestCountry1")), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.Is<int>(id => id == 10)), Times.Never);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        Assert.Empty(result.Albums);
    }

    [Fact]
    public async Task UpdateArtistAsync_NullRequest_ReturnsInvalidRequest()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var result = await service.UpdateArtistAsync(1, null);
        Assert.Equal(ArtistStatus.InvalidRequest, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateArtistAsync_InvalidId_ReturnsInvalidId(int id)
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(id))
            .ReturnsAsync(new Artist());
        var result = await service.UpdateArtistAsync(id, request);
        Assert.Equal(ArtistStatus.InvalidId, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateArtistAsync_NegativeId_ReturnsInvalidId()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        var result = await service.UpdateArtistAsync(-1, request);
        Assert.Equal(ArtistStatus.InvalidId, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateArtistAsync_ArtistDoesNotExist_ReturnsNotFound()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        var result = await service.UpdateArtistAsync(1, request);
        Assert.Equal(ArtistStatus.NotFound, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_NameSpecifiedAsNull_ReturnsInvalidName()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(new Artist { Name = null });
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidName, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_EmptyName_ReturnsInvalidName()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = "",
                IsSpecified = true
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Artist { Name = "" });
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidName, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_WhitespaceName_ReturnsInvalidName()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Artist { Name = " " });
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidName, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_ValidName_UpdatesName()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = "Test",
                IsSpecified = true
            }
        };
        var artist = new Artist { Name = "TestArtist" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Equal("Test", artist.Name);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_EmptyCountry_ReturnsInvalidCountry()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Country = new Optional<string?>
            {
                Value = "",
                IsSpecified = true
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Artist { Country = "" });
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidCountry, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_WhitespaceCountry_ReturnsInvalidCountry()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Country = new Optional<string?>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Artist { Country = " " });
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidCountry, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_CountrySpecifiedAsNull_ClearsCountry()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Country = new Optional<string?>
            {
                Value = null,
                IsSpecified = true
            }
        };
        var artist = new Artist { Name = "TestArtist", Country = null };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Null(artist.Country);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_ValidCountry_UpdatesCountry()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Country = new Optional<string?>
            {
                Value = "USA",
                IsSpecified = true
            }
        };
        var artist = new Artist { Name = "TestArtist", Country = "Ukraine" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Equal("USA", artist.Country);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_EmptyRequest_ReturnsOk()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto();
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Artist());
        var result = await service.UpdateArtistAsync(1, request);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_NameNotSpecified_KeepsOriginalName()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = "Test",
                IsSpecified = false
            }
        };
        var artist = new Artist { Name = "Old name" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Equal("Old name", artist.Name);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }
    [Fact]
    public async Task UpdateArtistAsync_CountryNotSpecified_KeepsOriginalCountry()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Country = new Optional<string?>
            {
                Value = "Test",
                IsSpecified = false
            }
        };
        var artist = new Artist { Country = "Old country" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Equal("Old country", artist.Country);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateArtistAsync_ValidRequest_UpdatesMultipleFields()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = "TestName",
                IsSpecified = true
            },
            Country =  new Optional<string?>
            {
                Value = "TestCountry",
                IsSpecified = true
            }
        };
        var artist = new Artist { Name = "Old name", Country = "Old Country" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        Assert.Equal("TestName", artist.Name);
        Assert.Equal("TestCountry", artist.Country);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }
    [Fact]
    public async Task UpdateArtistAsync_OneFieldInvalid_DoesNotUpdateAnyField()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var request = new ArtistDto.UpdateArtistRequestDto
        {
            Name = new Optional<string?>
            {
                Value = "TestName",
                IsSpecified = true
            },
            Country =  new Optional<string?>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        var artist = new Artist { Name = "Old Name", Country = "Old Country" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.UpdateArtistAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(ArtistStatus.InvalidCountry, result.Status);
        Assert.Equal("Old Name", artist.Name);
        Assert.Equal("Old Country", artist.Country);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteArtistAsync_InvalidId_ReturnsInvalidId(int id)
    {
        var mockArtistRepository = new Mock<IArtistRepository>();
        var service = new ArtistService(mockArtistRepository.Object);

        var result = await service.DeleteArtistAsync(id);

        Assert.Equal(ArtistStatus.InvalidId, result.Status);

        mockArtistRepository.Verify(
            repository => repository.GetByIdAsync(It.IsAny<int>()),
            Times.Never);

        mockArtistRepository.Verify(
            repository => repository.Remove(It.IsAny<Artist>()),
            Times.Never);

        mockArtistRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task DeleteArtistAsync_ArtistDoesNotExist_ReturnsNotFound()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Artist?)null);
        var result = await service.DeleteArtistAsync(999);
        Assert.Equal(ArtistStatus.NotFound, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockArtistRepository
            .Verify(x => x.Remove(It.IsAny<Artist>()), Times.Never);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task DeleteArtistAsync_ArtistExists_DeletesArtist()
    {
        Mock<IArtistRepository> mockArtistRepository
            = new Mock<IArtistRepository>();
        ArtistService service = new ArtistService(
            mockArtistRepository.Object);
        var artist = new Artist { Id =1, Name = "Old name" };
        mockArtistRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(artist);
        var result = await service.DeleteArtistAsync(1);
        Assert.Equal(ArtistStatus.Ok, result.Status);
        mockArtistRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockArtistRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockArtistRepository
            .Verify(x => x.Remove(It.IsAny<Artist>()), Times.Once);
    }
}