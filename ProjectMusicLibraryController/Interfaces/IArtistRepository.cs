using ProjectMusicLibraryController.Entities;
namespace ProjectMusicLibraryController.Interfaces;

public interface IArtistRepository
{
    Task<Artist?> GetByIdAsync(int id);
    Task<List<Artist>> GetAllAsync();
    Task AddAsync(Artist artist);
    void Remove(Artist artist);
    Task SaveChangesAsync();
}