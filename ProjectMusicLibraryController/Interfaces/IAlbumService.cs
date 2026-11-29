using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IAlbumService
{
    Task<AlbumDto.AlbumResponseDto?> GetAlbumAsync(int id);
    Task<List<AlbumDto.AlbumResponseDto>> GetAllAlbumsAsync();
    Task<AlbumDto.AlbumResponseDto?> CreateAlbumAsync(AlbumDto.CreateAlbumRequestDto request);
    Task<AlbumResult> UpdateAlbumAsync(int id, AlbumDto.UpdateAlbumRequestDto request);
    Task<AlbumResult> DeleteAlbumAsync(int id);
}
public record AlbumResult(AlbumStatus Status, string? Token = null);

public enum AlbumStatus
{
    Ok,
    NotFound,
    InvalidRequest,
    InvalidId,
    ArtistNotFound,
    InvalidArtistId,
    InvalidTitle,
    InvalidReleaseDate
}