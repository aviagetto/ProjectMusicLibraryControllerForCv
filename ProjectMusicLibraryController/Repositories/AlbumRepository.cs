using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class AlbumRepository : IAlbumRepository
{
    private readonly AppDbContext _context;

    public AlbumRepository(AppDbContext context) =>
        _context = context;

    public async Task<Album?> GetByIdAsync(int id) =>
        await _context.Albums
            .Include(a => a.Artist)
            .Include(a => a.Tracks)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<List<int>> GetExistingAlbumIdsAsync(List<int> albumIds) =>
        await _context.Albums
            .Where(a => albumIds
                .Contains(a.Id))
            .Select(a => a.Id)
            .ToListAsync();

    public async Task<List<Album>> GetAllAsync() =>
        await _context.Albums
            .AsNoTracking()
            .Include(a => a.Artist)
            .Include(a => a.Tracks)
            .ToListAsync();

    public async Task<Dictionary<int, string>> GetExistingAlbumTitlesAsync(List<int> albumIds) =>
        await _context.Albums
            .Where(a => albumIds.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a.Title);

    public async Task AddAsync(Album album) =>
        await _context.Albums.AddAsync(album);

    public void Remove(Album album) =>
        _context.Albums.Remove(album);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}