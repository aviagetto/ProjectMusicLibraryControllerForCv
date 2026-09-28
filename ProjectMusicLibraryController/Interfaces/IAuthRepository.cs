using ProjectMusicLibraryController.Entities;

namespace ProjectMusicLibraryController.Interfaces;

public interface IAuthRepository
{
    Task<bool> UserExistsAsync(string username);
    Task<User?> GetUserByUsernameAsync(string username);
    Task<User?> GetUserByIdAsync(int id);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}