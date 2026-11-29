using Moq;
using ProjectMusicLibraryController;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Services;

namespace ProjectMusicLibraryController.Tests.Services;

public class RelationsServiceTests
{
    [Fact]
    public async Task AddGenreToArtist_ValidIds_AddsGenreAndSaves()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);

        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };

        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);

        mockRepository
            .Setup(repository => repository.GetGenreAsync(3))
            .ReturnsAsync(genre);

        mockRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await service.AddGenreToArtistAsync(7, 3);

        Assert.Equal(RelationsStatus.Ok, result.Status);
        Assert.Contains(genre, artist.Genres);
        Assert.Single(artist.Genres);

        Assert.NotNull(result.Data);
        Assert.Single(result.Data);
        Assert.Equal(3, result.Data[0].Id);
        Assert.Equal("Rock", result.Data[0].Name);
        Assert.Equal(1, result.Data[0].ArtistCount);

        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7),
            Times.Once);

        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Once);

        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task AddGenreToArtist_ArtistNotFound_ReturnsArtistNotFound()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var result = await service.AddGenreToArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.ArtistNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Never);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AddGenreToArtist_GenreNotFound_ReturnsGenreNotFound()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };
        mockRepository
            .Setup(x => x.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        mockRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);
        var result = await service.AddGenreToArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.GenreNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7),
            Times.Once);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AddGenreToArtist_AlreadyLinked_ReturnsAlreadyLinked()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };
        artist.Genres.Add(genre);
        mockRepository
            .Setup(repository => repository.GetGenreAsync(3))
            .ReturnsAsync(genre);
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        var result = await service.AddGenreToArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.AlreadyLinked, result.Status);
        Assert.Equal(3, result.ConflictId);
        Assert.Contains(genre, artist.Genres);
        Assert.Single(artist.Genres);

        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RemoveGenreFromArtist_LinkExists_RemovesGenreAndSaves()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };
        artist.Genres.Add(genre);
        mockRepository
            .Setup(repository => repository.GetGenreAsync(3))
            .ReturnsAsync(genre);
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        var result = await service.RemoveGenreFromArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.Ok, result.Status);
        Assert.DoesNotContain(genre, artist.Genres);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Once);
        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7), Times.Once);
    }

    [Fact]
    public async Task RemoveGenreFromArtist_ArtistNotFound_ReturnsArtistNotFound()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var result = await service.RemoveGenreFromArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.ArtistNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Never);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RemoveGenreFromArtist_GenreNotFound_ReturnsGenreNotFound()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        mockRepository
            .Setup(repository => repository.SaveChangesAsync())
            .Returns(Task.CompletedTask);
        var result = await service.RemoveGenreFromArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.GenreNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Once);
        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RemoveGenreFromArtist_NotLinked_ReturnsNotLinked()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };
        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };
        mockRepository
            .Setup(repository => repository.GetGenreAsync(3))
            .ReturnsAsync(genre);
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        var result = await service.RemoveGenreFromArtistAsync(7, 3);
        Assert.Equal(RelationsStatus.NotLinked, result.Status);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(3),
            Times.Once);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetGenresForArtist_GenresExist_ReturnsGenreDtos()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        var artist = new Artist { Id = 7 };

        var genre = new Genre
        {
            Id = 3,
            Name = "Rock",
            Artists = new List<Artist> { artist }
        };

        artist.Genres.Add(genre);
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);
        var result = await service.GetGenresForArtistAsync(7);
        Assert.Equal(RelationsStatus.Ok, result.Status);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.Count);
        Assert.Equal("Rock", result.Data[0].Name);
        Assert.Equal(3, result.Data[0].Id);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(It.IsAny<int>()),
            Times.Never);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetGenresForArtist_NoGenres_ReturnsEmptyList()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);

        var artist = new Artist
        {
            Id = 7,
            Genres = new List<Genre>()
        };

        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync(artist);

        var result = await service.GetGenresForArtistAsync(7);

        Assert.Equal(RelationsStatus.Ok, result.Status);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);

        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7),
            Times.Once);

        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task GetGenresForArtist_ArtistNotFound_ReturnsArtistNotFound()
    {
        var mockRepository = new Mock<IRelationsRepository>();
        var service = new RelationsService(mockRepository.Object);
        mockRepository
            .Setup(repository => repository.GetArtistWithGenresAsync(7))
            .ReturnsAsync((Artist?)null);
        var result = await service.GetGenresForArtistAsync(7);
        Assert.Equal(RelationsStatus.ArtistNotFound, result.Status);
        mockRepository.Verify(
            repository => repository.GetArtistWithGenresAsync(7),
            Times.Once);
        mockRepository.Verify(
            repository => repository.GetGenreAsync(It.IsAny<int>()),
            Times.Never);
        mockRepository.Verify(
            repository => repository.SaveChangesAsync(),
            Times.Never);
    }
}