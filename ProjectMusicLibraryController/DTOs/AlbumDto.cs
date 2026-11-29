using System.ComponentModel.DataAnnotations;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.DTOs;

public class AlbumDto
{
    public record AlbumResponseDto(int Id,string? Title, string? ArtistName, List<string> Tracks, DateTime? ReleaseDate, int? ArtistId);
    public class CreateAlbumRequestDto
    {
        [Required, StringLength(30, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }
        [Required]
        public int ArtistId { get; set; }
    }

    public class UpdateAlbumRequestDto
    {
        public Optional<string?> Title { get; set; } = new();
        public Optional<DateTime?> ReleaseDate { get; set; } = new();
        public Optional<int?> ArtistId { get; set; } = new();
    }
}