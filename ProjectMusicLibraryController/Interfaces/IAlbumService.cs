using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IAlbumService
{
    Task<AlbumDTO.AlbumResponseDto?> GetAlbumAsync(int id);
    Task<List<AlbumDTO.AlbumResponseDto>> GetAllAlbumsAsync();
    Task<AlbumDTO.AlbumResponseDto?> CreateAlbumAsync(AlbumDTO.CreateAlbumRequestDTO request);
    Task<bool> UpdateAlbumAsync(int id,AlbumDTO.UpdateAlbumRequestDTO request);
    Task<bool> DeleteAlbumAsync(int id);
}