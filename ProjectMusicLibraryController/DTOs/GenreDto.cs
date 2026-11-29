using System.ComponentModel.DataAnnotations;
using ProjectMusicLibraryController.Optionals;

namespace ProjectMusicLibraryController.DTOs;

public class GenreDto
{
    public record GenreResponseDTO(int Id, string Name, int ArtistCount);

    public class GenreCreateRequestDTO
    {
        [Required] public string Name { get; set; } = string.Empty;
    }

    public class GenreUpdateRequestDto
    {
        public Optional<string> Name { get; set; } = new();
    }
}