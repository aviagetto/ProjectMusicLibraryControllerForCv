using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class RelationsService : IRelationsService
{
    private readonly IRelationsRepository _repository;

    public RelationsService(IRelationsRepository repository)
    {
        _repository = repository;
    }

    public async Task<RelationsResult> AddGenreToArtistAsync(int artistId, int genreId)
    {
        var artist = await _repository.GetArtistWithGenresAsync(artistId);
        if (artist is null)
            return new RelationsResult(RelationsStatus.ArtistNotFound);

        var genre = await _repository.GetGenreAsync(genreId);
        if (genre is null)
            return new RelationsResult(RelationsStatus.GenreNotFound);

        if (artist.Genres.Any(g => g.Id == genreId))
            return new RelationsResult(RelationsStatus.AlreadyLinked, ConflictId: genreId);

        artist.Genres.Add(genre);
        await _repository.SaveChangesAsync();

        return new RelationsResult(RelationsStatus.Ok, MapGenres(artist));
    }

    public async Task<RelationsResult> RemoveGenreFromArtistAsync(int artistId, int genreId)
    {
        var artist = await _repository.GetArtistWithGenresAsync(artistId);
        if (artist is null)
            return new RelationsResult(RelationsStatus.ArtistNotFound);

        var genre = await _repository.GetGenreAsync(genreId);
        if (genre is null)
            return new RelationsResult(RelationsStatus.GenreNotFound);

        if (!artist.Genres.Any(g => g.Id == genreId))
            return new RelationsResult(RelationsStatus.NotLinked);

        artist.Genres.Remove(genre);
        await _repository.SaveChangesAsync();

        return new RelationsResult(RelationsStatus.Ok, MapGenres(artist));
    }

    public async Task<RelationsResult> GetGenresForArtistAsync(int artistId)
    {
        var artist = await _repository.GetArtistWithGenresAsync(artistId);
        if (artist is null)
            return new RelationsResult(RelationsStatus.ArtistNotFound);

        return new RelationsResult(RelationsStatus.Ok, MapGenres(artist));
    }

    private static List<GenreDto.GenreResponseDTO> MapGenres(Entities.Artist artist)
    {
        return artist.Genres
            .Select(g => new GenreDto.GenreResponseDTO(g.Id, g.Name, g.Artists.Count))
            .ToList();
    }
}