using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class GenreService : IGenreService
{
    private readonly IGenreRepository _repository;

    public GenreService(IGenreRepository repository) =>
        _repository = repository;

    public async Task<GenreDTO.GenreResponseDTO?> GetGenreAsync(int id)
    {
        var genre = await _repository.GetByIdAsync(id);
        return genre is null ? null : MapToDto(genre);
    }

    public async Task<List<GenreDTO.GenreResponseDTO>> GetAllGenresAsync()
    {
        var genres = await _repository.GetAllAsync();
        return genres.Select(MapToDto).ToList();
    }

    public async Task<GenreDTO.GenreResponseDTO> CreateGenreAsync(GenreDTO.GenreCreateRequestDTO request)
    {
        var genre = new Genre
        {
            Name = request.Name
        };
        await _repository.AddAsync(genre);
        await _repository.SaveChangesAsync();
        return MapToDto(genre);
    }

    public async Task<bool> UpdateGenreAsync(int id, GenreDTO.GenreUpdateRequestDTO request)
    {
        var genre = await _repository.GetByIdAsync(id);
        if (genre is null)
            return false;
        if (request.Name is not null)
            genre.Name = request.Name;
        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteGenreAsync(int id)
    {
        var genre = await _repository.GetByIdAsync(id);
        if (genre is null)
            return false;
        _repository.Remove(genre);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static GenreDTO.GenreResponseDTO MapToDto(Genre genre)
    {
        return new GenreDTO.GenreResponseDTO(
            genre.Id,
            genre.Name,
            genre.Artists.Count
        );
    }
}