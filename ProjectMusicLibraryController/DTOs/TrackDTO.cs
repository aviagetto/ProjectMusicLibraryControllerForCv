using System.ComponentModel.DataAnnotations;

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
        string? AlbumTitle);

    public class TrackCreateRequestDTO
    {
        [Required, StringLength(30, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        public int AlbumId { get; set; }

        [Range(1, 999)]
        public int TrackNumber { get; set; }

        public TimeSpan? Duration { get; set; }
    }

    public record TrackUpdateRequestDTO(
        string? Title,
        int? AlbumId,
        int? TrackNumber,
        TimeSpan? Duration
    );
}