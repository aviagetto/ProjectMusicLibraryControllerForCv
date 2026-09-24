using System.ComponentModel.DataAnnotations;

namespace ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

public class AlbumDTO
{
    public record AlbumResponseDto(int Id,string? Title, string? ArtistName, List<string> Tracks, DateTime ReleaseDate, int ArtistId);
    public class CreateAlbumRequestDTO
    {
        [Required, StringLength(30, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }
        [Required]
        public int ArtistId { get; set; }
    }    public record UpdateAlbumRequestDTO(string? Title, DateTime? ReleaseDate, int? ArtistId);    
}