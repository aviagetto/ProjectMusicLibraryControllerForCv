using Moq;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Optionals;
using ProjectMusicLibraryController.Services;

namespace ProjectMusicLibraryController.Tests.Services;

public class GenreServiceTests
{
    [Fact]
    public async Task GetGenreAsync_GenreExists_ReturnsGenreDto()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var genre = new Genre
        {
            Id = 1,
            Name = "Rock",
            Artists = new List<Artist>
            {
                new Artist { Name = "TestArtist1" },
                new Artist { Name = "TestArtist2" },
                new Artist { Name = "TestArtist3" },
            }
        };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(1))
            .ReturnsAsync(genre);
        var result = await service.GetGenreAsync(1);
        Assert.NotNull(result);
        Assert.Equal(genre.Id, result.Id);
        Assert.Equal(genre.Name, result.Name);
        Assert.Equal(3, result.ArtistCount);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetGenreAsync_GenreDoesNotExist_ReturnsNull()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Genre?)null);
        var result = await service.GetGenreAsync(999);
        Assert.Null(result);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetAllGenresAsync_GenresExist_ReturnsGenreDtos()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        List<Genre> genres = new List<Genre>
        {
            new Genre
            {
                Id= 1,Name = "Rock", Artists = new List<Artist>
                {
                    new Artist { Name = "TestArtist1" },
                    new Artist { Name = "TestArtist2" },
                    new Artist { Name = "TestArtist3" },
                }
            },
            new Genre
            {
                Id = 2,Name = "Rap", Artists = new List<Artist>
                {
                    new Artist { Name = "TestArtist4" },
                    new Artist { Name = "TestArtist5" },
                    new Artist { Name = "TestArtist6" },
                }
            }
        };
        mockGenreRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(genres);
        var result = await service.GetAllGenresAsync();
        Assert.NotNull(result);
        Assert.Equal(genres.Count, result.Count);
        Assert.Equal("Rock", result[0].Name);
        Assert.Equal("Rap", result[1].Name);
        Assert.Equal(3, result[0].ArtistCount);
        Assert.Equal(3, result[1].ArtistCount);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
        mockGenreRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllGenresAsync_NoGenres_ReturnsEmptyList()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        mockGenreRepository
            .Setup(x => x.GetAllAsync())
            .ReturnsAsync(new List<Genre>());
        var result = await service.GetAllGenresAsync();
        Assert.NotNull(result);
        Assert.Empty(result);
        mockGenreRepository
            .Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task CreateGenreAsync_ValidRequest_CreatesGenre()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreCreateRequestDTO
        {
            Name = "Rock"
        };
        Genre savedGenre = null!;
        mockGenreRepository
            .Setup(x => x.AddAsync(It.IsAny<Genre>()))
            .Callback<Genre>(genre =>
            {
                savedGenre = genre;
                genre.Id = 10;
            });
        var result = await service.CreateGenreAsync(request);
        Assert.NotNull(result);
        Assert.Equal("Rock", result.Name);
        mockGenreRepository
            .Verify(x => x.AddAsync(It.Is<Genre>(x => x.Name == "Rock")), Times.Once);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        Assert.Empty(savedGenre.Artists);
    }

    [Fact]
    public async Task UpdateGenreAsync_NullRequest_ReturnsInvalidRequest()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var result = await service.UpdateGenreAsync(1, null);
        Assert.Equal(GenreStatus.InvalidRequest, result.Status);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UpdateGenreAsync_InvalidId_ReturnsInvalidId(int id)
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        var result = await service.UpdateGenreAsync(id, request);
        Assert.Equal(GenreStatus.InvalidId, result.Status);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task UpdateGenreAsync_GenreDoesNotExist_ReturnsNotFound()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto();
        var result = await service.UpdateGenreAsync(1, request);
        Assert.Equal(GenreStatus.NotFound, result.Status);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGenreAsync_NameNotSpecified_ReturnsOk()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto
        {
            Name = new Optional<string>
            {
                Value = "Test",
                IsSpecified = false
            }
        };
        var genre = new Genre { Name = "Old Genre" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.UpdateGenreAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.Ok, result.Status);
        Assert.Equal("Old Genre", genre.Name);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGenreAsync_NameSpecifiedAsNull_ReturnsInvalidName()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto
        {
            Name = new Optional<string>
            {
                Value = null,
                IsSpecified = true
            }
        };
        var genre = new Genre { Name = "Rock" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.UpdateGenreAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.InvalidName, result.Status);
        Assert.Equal("Rock", genre.Name);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGenreAsync_EmptyName_ReturnsInvalidName()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto
        {
            Name = new Optional<string>
            {
                Value = "",
                IsSpecified = true
            }
        };
        var genre = new Genre { Name = "Rock" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.UpdateGenreAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.InvalidName, result.Status);
        Assert.Equal("Rock", genre.Name);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGenreAsync_WhitespaceName_ReturnsInvalidName()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto
        {
            Name = new Optional<string>
            {
                Value = " ",
                IsSpecified = true
            }
        };
        var genre = new Genre { Name = "Rock" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.UpdateGenreAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.InvalidName, result.Status);
        Assert.Equal("Rock", genre.Name);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task UpdateGenreAsync_ValidName_UpdatesName()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var request = new GenreDto.GenreUpdateRequestDto
        {
            Name = new Optional<string>
            {
                Value = "Test",
                IsSpecified = true
            }
        };
        var genre = new Genre { Name = "Rock" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.UpdateGenreAsync(1, request);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.Ok, result.Status);
        Assert.Equal("Test", genre.Name);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DeleteGenreAsync_InvalidId_ThrowsArgumentOutOfRangeException(int id)
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.DeleteGenreAsync(id));
        Assert.Equal("id", exception.ParamName);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.Remove(It.IsAny<Genre>()), Times.Never);
    }

    [Fact]
    public async Task DeleteGenreAsync_GenreDoesNotExist_ReturnsNotFound()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(999))
            .ReturnsAsync((Genre?)null);
        var result = await service.DeleteGenreAsync(999);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.NotFound, result.Status);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Never);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public async Task DeleteGenreAsync_GenreExists_DeletesGenre()
    {
        Mock<IGenreRepository> mockGenreRepository
            = new Mock<IGenreRepository>();
        GenreService service
            = new GenreService(mockGenreRepository.Object);
        var genre = new Genre { Id = 1, Name = "Rock" };
        mockGenreRepository
            .Setup(x => x.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(genre);
        var result = await service.DeleteGenreAsync(1);
        Assert.NotNull(result);
        Assert.Equal(GenreStatus.Ok, result.Status);
        mockGenreRepository
            .Verify(x => x.SaveChangesAsync(), Times.Once);
        mockGenreRepository
            .Verify(x => x.GetByIdAsync(It.IsAny<int>()), Times.Once);
        mockGenreRepository.Verify(
            x => x.Remove(genre),
            Times.Once);
    }
}