namespace ProjectMusicLibraryController.DTOs;

public class GenreDTO
{
    public record GenreResponseDTO(int Id, string Name, int ArtistCount);
    public record GenreCreateRequestDTO(int Id, string? Name);
    public record GenreUpdateRequestDTO(string? Name);
}