namespace ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

public class TrackDTO
{
    public record TrackResponseDTO(
        int Id,
        string? Title,
        TimeSpan? Duration,
        int TrackNumber,
        int AlbumId,
        string? AlbumName);

    public record TrackCreateRequestDTO(
        string? Title,
        int AlbumId,
        int TrackNumber,
        TimeSpan? Duration

    );

    public record TrackUpdateRequestDTO(
        string? Title,
        int AlbumId,
        int TrackNumber,
        TimeSpan? Duration
    );
}