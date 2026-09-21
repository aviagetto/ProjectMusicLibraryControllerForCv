using ProjectMusicLibraryController.Entities;
namespace ProjectMusicLibraryController.Interfaces;

public interface IAlbumRepository
{
    Task<Album?> GetByIdAsync(int id);
    Task<List<Album>> GetAllAsync();
    Task<List<int>> GetExistingAlbumIdsAsync(List<int> albumIds);
    Task<Dictionary<int, string>> GetExistingAlbumTitlesAsync(List<int> albumIds);
    Task AddAsync(Album album);
    void Remove(Album album);
    Task SaveChangesAsync();
}