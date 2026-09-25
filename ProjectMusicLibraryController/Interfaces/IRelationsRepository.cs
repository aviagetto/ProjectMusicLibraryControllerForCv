namespace ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.Entities;

public interface IRelationsRepository
{
    Task<Artist?> GetArtistWithGenresAsync(int artistId);
    Task<Genre?> GetGenreAsync(int genreId);
    Task SaveChangesAsync();
}