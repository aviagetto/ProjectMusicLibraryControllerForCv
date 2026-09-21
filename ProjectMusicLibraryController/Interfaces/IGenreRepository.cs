using ProjectMusicLibraryController.Entities;

namespace ProjectMusicLibraryController.Interfaces;

public interface IGenreRepository
{
    Task<Genre?> GetByIdAsync(int id);
    Task<List<Genre>> GetAllAsync();
    Task AddAsync(Genre genre);
    void Remove(Genre genre);
    Task SaveChangesAsync();
}