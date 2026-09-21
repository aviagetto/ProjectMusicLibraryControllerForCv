using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class ArtistRepository : IArtistRepository
{
    private readonly AppDbContext _context;

    public ArtistRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Artist?> GetByIdAsync(int id)
    {
        return await _context.Artists
            .Include(a => a.Albums)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<List<Artist>> GetAllAsync()
    {
        return await _context.Artists
            .AsNoTracking()
            .Include(a => a.Albums)
            .ToListAsync();
    }

    public async Task AddAsync(Artist artist) =>
        await _context.Artists.AddAsync(artist);

    public void Remove(Artist artist) =>
        _context.Artists.Remove(artist);


    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}