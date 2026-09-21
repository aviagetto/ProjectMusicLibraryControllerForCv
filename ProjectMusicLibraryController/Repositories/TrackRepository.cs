using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class TrackRepository : ITrackRepository
{
    private readonly AppDbContext _context;

    public TrackRepository(AppDbContext context) =>
        _context = context;

    public async Task<Track?> GetByIdAsync(int id) =>
        await _context.Tracks
            .Include(a => a.Album)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<List<Track>> GetAllAsync() =>
        await _context.Tracks
            .AsNoTracking()
            .Include(a => a.Album)
            .ToListAsync();

    public async Task AddAsync(Track track) =>
        await _context.Tracks.AddAsync(track);

    public async Task AddRangeAsync(List<Track> tracks) =>
        await _context.Tracks.AddRangeAsync(tracks);
    
    public void Remove(Track track) =>
        _context.Tracks.Remove(track);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}