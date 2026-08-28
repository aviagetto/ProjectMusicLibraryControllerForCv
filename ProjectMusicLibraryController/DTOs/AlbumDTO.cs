namespace ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

public class AlbumDTO
{
    public record AlbumResponseDto(int Id, string? Title, string? ArtistName, List<string> Tracks, DateTime ReleaseDate);
    public record CreateAlbumRequestDTO(string? Title, DateTime ReleaseDate, int ArtistId);
    public record UpdateAlbumRequestDTO(string Title, DateTime ReleaseDate, int ArtistId);
    
}