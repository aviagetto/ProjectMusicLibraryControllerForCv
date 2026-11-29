using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IGenreService
{
    Task<GenreDto.GenreResponseDTO?> GetGenreAsync(int id);
    Task<List<GenreDto.GenreResponseDTO>> GetAllGenresAsync();
    Task<GenreDto.GenreResponseDTO?> CreateGenreAsync(GenreDto.GenreCreateRequestDTO request);
    Task<GenreResult> UpdateGenreAsync(int id, GenreDto.GenreUpdateRequestDto request);
    Task<GenreResult> DeleteGenreAsync(int id);
}
public record GenreResult(GenreStatus Status, string? Token = null);

public enum GenreStatus
{
    Ok,
    NotFound,
    InvalidName,
    InvalidRequest,
    InvalidId
}