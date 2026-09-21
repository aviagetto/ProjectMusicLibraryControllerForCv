using ProjectMusicLibraryController.Entities;

namespace ProjectMusicLibraryController.Interfaces;

public interface ITrackRepository
{
    Task<Track?> GetByIdAsync(int id);
    Task<List<Track>> GetAllAsync();
    Task AddAsync(Track track);
    Task AddRangeAsync(List<Track> tracks);
    void Remove(Track track);
    Task SaveChangesAsync();
}