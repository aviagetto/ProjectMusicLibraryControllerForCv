namespace ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.DTOs;

public interface IRelationsService
{
    Task<RelationsResult> AddGenreToArtistAsync(int artistId, int genreId);
    Task<RelationsResult> RemoveGenreFromArtistAsync(int artistId, int genreId);
    Task<RelationsResult> GetGenresForArtistAsync(int artistId);
}

public enum RelationsStatus { Ok, ArtistNotFound, GenreNotFound, AlreadyLinked, NotLinked }

public record RelationsResult(RelationsStatus Status, List<GenreDTO.GenreResponseDTO>? Data = null, int? ConflictId = null);