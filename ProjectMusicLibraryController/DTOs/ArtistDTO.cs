namespace ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

public class ArtistDTO
{
        public record CreateArtistRequestDto(string Name, string? Country);
        public record UpdateArtistRequestDto(string? Name, string? Country);
    
        public record ArtistResponseDto(int Id, string Name, string? Country, List<string> Albums);
    }