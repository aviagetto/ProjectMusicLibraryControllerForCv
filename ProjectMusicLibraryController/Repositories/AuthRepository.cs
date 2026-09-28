using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly AppDbContext _context;

    public AuthRepository(AppDbContext context) =>
        _context = context;

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
    public async Task<bool> UserExistsAsync(string username) =>
        await _context.Users.AnyAsync(u => u.Username == username);

    public async Task<User?> GetUserByIdAsync(int id) =>
        await _context.Users
            .FindAsync(id);

    public async Task<User?> GetUserByUsernameAsync(string username) =>
        await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Username == username);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}