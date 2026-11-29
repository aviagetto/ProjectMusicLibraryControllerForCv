using System.ComponentModel.DataAnnotations;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.DTOs;

public class TrackDto
{
    public record TrackResponseDTO(
        int Id,
        string? Title,
        TimeSpan? Duration,
        int? TrackNumber,
        int? AlbumId,
        string? AlbumTitle);

    public class TrackCreateRequestDTO
    {
        [Required, StringLength(30, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;
        [ Required,Range(1, int.MaxValue)]
        public int AlbumId { get; set; }

        [Range(1, 999)]
        public int TrackNumber { get; set; }
        [Range(typeof(TimeSpan), "00:00:01", "01:00:01")]
        public TimeSpan? Duration { get; set; }
    }
    
    public class UpdateTrackRequestDto
    {
        public Optional<string?> Title { get; set; } = new();
        public Optional<int?> AlbumId { get; set; } = new();
        public Optional<int?> TrackNumber { get; set; } = new();
        public Optional<TimeSpan?> Duration { get; set; } = new();
    }
}