using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly AppDbContext _context;

    public GenreRepository(AppDbContext context) =>
        _context = context;

    public async Task<Genre?> GetByIdAsync(int id) =>
        await _context.Genres
            .Include(g => g.Artists)
            .FirstOrDefaultAsync(g => g.Id == id);

    public async Task<List<Genre>> GetAllAsync() =>
        await _context.Genres
            .AsNoTracking()
            .Include(g => g.Artists)
            .ToListAsync();

    public async Task AddAsync(Genre genre) =>
        await _context.Genres.AddAsync(genre);

    public  void Remove(Genre genre) =>
        _context.Genres.Remove(genre);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}