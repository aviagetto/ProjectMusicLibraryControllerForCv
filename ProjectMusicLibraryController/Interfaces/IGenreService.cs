using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IGenreService
{
    Task<GenreDTO.GenreResponseDTO?> GetGenreAsync(int id);
    Task<List<GenreDTO.GenreResponseDTO>> GetAllGenresAsync();
    Task<GenreDTO.GenreResponseDTO?> CreateGenreAsync(GenreDTO.GenreCreateRequestDTO request);
    Task<bool> UpdateGenreAsync(int id, GenreDTO.GenreUpdateRequestDTO request);
    Task<bool> DeleteGenreAsync(int id);
}