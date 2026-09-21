using System.ComponentModel.DataAnnotations;

namespace ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

public class ArtistDTO
{
    public class CreateArtistRequestDto
    {
        [Required, StringLength(50, MinimumLength = 1)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(30, MinimumLength = 1)]
        public string Country { get; set; } = string.Empty;
    } public record UpdateArtistRequestDto(string? Name, string? Country);
    
        public record ArtistResponseDto(int Id, string Name, string? Country, List<string> Albums);
    }