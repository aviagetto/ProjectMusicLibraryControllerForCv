using System.ComponentModel.DataAnnotations;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.DTOs;

public class ArtistDto
{
    public class CreateArtistRequestDto
    {
        [Required, StringLength(30, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(30, MinimumLength = 1)]
        public string Country { get; set; } = string.Empty;
    }

    public class UpdateArtistRequestDto
    {
        public Optional<string?> Name { get; set; } = new();
        public Optional<string?> Country { get; set; } = new();
    }
    public record ArtistResponseDto(int Id, string Name, string? Country, List<string> Albums);
}