using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Repositories;
using ProjectMusicLibraryController.Services;
using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Tests.Integration;

public class PostgresPersistenceTests
{
    private const string TestConnectionString =
        "Host=localhost;Port=5434;Database=music_library_test;" +
        "Username=test_user;Password=local_test_password";

    [Fact]
    public async Task AddGenreToArtist_ValidIds_PersistsRelation()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(TestConnectionString)
            .Options;

        await using var context = new AppDbContext(options);

        await context.Database.MigrateAsync();

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        var artist = new Artist
        {
            Name = "Test Artist",
            Country = "Test Country"
        };

        var genre = new Genre { Name = "Test Genre" };

        context.Artists.Add(artist);
        context.Genres.Add(genre);
        await context.SaveChangesAsync();

        var repository = new RelationsRepository(context);
        var service = new RelationsService(repository);

        var result = await service.AddGenreToArtistAsync(artist.Id, genre.Id);

        Assert.Equal(RelationsStatus.Ok, result.Status);

        context.ChangeTracker.Clear();

        var savedArtist = await context.Artists
            .Include(a => a.Genres)
            .SingleAsync(a => a.Id == artist.Id);

        Assert.Contains(savedArtist.Genres, savedGenre => savedGenre.Id == genre.Id);

        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task RemoveGenreFromArtist_LinkExists_PersistsRemoval()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(TestConnectionString)
            .Options;
        await using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();
        await using var transaction =
            await context.Database.BeginTransactionAsync();
        var artist = new Artist
        {
            Name = "Test Artist",
            Country = "Test Country"
        };

        var genre = new Genre { Name = "Test Genre" };

        context.Artists.Add(artist);
        context.Genres.Add(genre);
        await context.SaveChangesAsync();
        var repository = new RelationsRepository(context);
        var service = new RelationsService(repository);
        artist.Genres.Add(genre);
        await context.SaveChangesAsync();
        var result = await service.RemoveGenreFromArtistAsync(artist.Id, genre.Id);
        Assert.Equal(RelationsStatus.Ok, result.Status);

        context.ChangeTracker.Clear();

        var savedArtist = await context.Artists
            .Include(a => a.Genres)
            .SingleAsync(a => a.Id == artist.Id);

        Assert.DoesNotContain(savedArtist.Genres, savedGenre => savedGenre.Id == genre.Id);

        await transaction.RollbackAsync();
    }

    [Fact]
    public async Task DeleteAlbum_WithTracks_KeepsTracksAndClearsAlbumReference()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(TestConnectionString)
            .Options;
        await using var context = new AppDbContext(options);
        await context.Database.MigrateAsync();
        await using var transaction =
            await context.Database.BeginTransactionAsync();
        var album = new Album
        {
            Title = "Test Album",
            Tracks = new List<Track>
            {
                new Track
                {
                    Title = "Test Track1",
                },

                new Track
                {
                    Title = "Test Track2",
                }
            }
        };
                album.Tracks[0].AlbumId = album.Id;
                album.Tracks[1].AlbumId = album.Id;
                context.Albums.Add(album);
                await context.SaveChangesAsync();
                var albumRepository = new AlbumRepository(context);
                var artistRepository = new ArtistRepository(context);
                var service = new AlbumService(albumRepository, artistRepository);
                var result = await service.DeleteAlbumAsync(album.Id);
                Assert.Equal(AlbumStatus.Ok, result.Status);
                context.ChangeTracker.Clear();
                var savedTracks = await context.Tracks
                .AsNoTracking()
                .OrderBy(track => track.Title)
                .ToListAsync();
                Assert.Equal(2, savedTracks.Count);
                Assert.Null(savedTracks[0].AlbumId);
                Assert.Null(savedTracks[1].AlbumId);
                await transaction.RollbackAsync();
            }
            [Fact]

        public async Task BulkCreateTracks_ValidRequest_PersistsAllTracks()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(TestConnectionString)
                .Options;
            await using var context = new AppDbContext(options);
            await context.Database.MigrateAsync();
            await using var transaction =
                await context.Database.BeginTransactionAsync();
            var album1 = new Album { Title = "Test Album1" };
            var album2 = new Album { Title = "Test Album2" };
            context.Albums.AddRange(album1, album2);
            await context.SaveChangesAsync();
            var tracks = new List<TrackDto.TrackCreateRequestDTO>
            {
                new()
                {
                    Title = "Test Track 1",
                    Duration = TimeSpan.FromMinutes(3),
                    TrackNumber = 1,
                    AlbumId = album1.Id
                },
                new()
                {
                    Title = "Test Track 2",
                    Duration = TimeSpan.FromMinutes(4),
                    TrackNumber = 2,
                    AlbumId = album2.Id
                }
            };

            var trackRepository = new TrackRepository(context);
            var albumRespository = new AlbumRepository(context);
            var service = new TrackService(trackRepository, albumRespository);
            var result = await service.CreateTracksAsync(tracks);
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            context.ChangeTracker.Clear();
            var savedTracks = await context.Tracks
                .AsNoTracking()
                .OrderBy(track => track.Title)
                .ToListAsync();

            Assert.Equal(2, savedTracks.Count);
            Assert.Equal("Test Track 1", savedTracks[0].Title);
            Assert.Equal(album1.Id, savedTracks[0].AlbumId);
            Assert.Equal("Test Track 2", savedTracks[1].Title);
            Assert.Equal(album2.Id, savedTracks[1].AlbumId);
            await transaction.RollbackAsync();
        }
    }