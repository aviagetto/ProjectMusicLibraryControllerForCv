using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class RelationsRepository : IRelationsRepository
{
    private readonly AppDbContext _context;

    public RelationsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Artist?> GetArtistWithGenresAsync(int artistId)
    {
        return await _context.Artists
            .Include(a => a.Genres)
            .ThenInclude(g => g.Artists)
            .FirstOrDefaultAsync(a => a.Id == artistId);
    }

    public async Task<Genre?> GetGenreAsync(int genreId)
    {
        return await _context.Genres.FirstOrDefaultAsync(g => g.Id == genreId);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}