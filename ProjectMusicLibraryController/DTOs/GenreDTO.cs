using System.ComponentModel.DataAnnotations;

namespace ProjectMusicLibraryController.DTOs;

public class GenreDTO
{
    public record GenreResponseDTO(int Id, string Name, int ArtistCount);
    public class GenreCreateRequestDTO
    {
        [Required]
        public string Name { get; set; } = string.Empty;
    }    public record GenreUpdateRequestDTO(string? Name);
}