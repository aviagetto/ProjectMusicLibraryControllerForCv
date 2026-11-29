using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class GenreService : IGenreService
{
    private readonly IGenreRepository _repository;

    public GenreService(IGenreRepository repository) =>
    _repository = repository;

    public async Task<GenreDto.GenreResponseDTO?> GetGenreAsync(int id)
    {
        var genre = await _repository.GetByIdAsync(id);
        return genre is null ? null : MapToDto(genre);
    }

    public async Task<List<GenreDto.GenreResponseDTO>> GetAllGenresAsync()
    {
        var genres = await _repository.GetAllAsync();
        return genres.Select(MapToDto).ToList();
    }

    public async Task<GenreDto.GenreResponseDTO?> CreateGenreAsync(GenreDto.GenreCreateRequestDTO? request)
    {
        var genre = new Genre
        {
            Name = request.Name
        };
        await _repository.AddAsync(genre);
        await _repository.SaveChangesAsync();
        return MapToDto(genre);
    }

    public async Task<GenreResult> UpdateGenreAsync(int id, GenreDto.GenreUpdateRequestDto? request)
    {
        if (request is null)
            return new  GenreResult(GenreStatus.InvalidRequest);
        if (id <= 0)
            return new  GenreResult(GenreStatus.InvalidId);
        var genre = await _repository.GetByIdAsync(id);
        if (genre is null)
            return new  GenreResult(GenreStatus.NotFound);
        if (!request.Name.IsSpecified)
            return new  GenreResult(GenreStatus.Ok);
        if (request.Name.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(request.Name.Value))
                return new GenreResult(GenreStatus.InvalidName);

            genre.Name = request.Name.Value;
        }
        await  _repository.SaveChangesAsync();
        return new  GenreResult(GenreStatus.Ok);
    }

    public async Task<GenreResult> DeleteGenreAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), "ID must be greater than 0");
        var genre = await _repository.GetByIdAsync(id);
        if (genre is null)
            return new GenreResult(GenreStatus.NotFound);
        _repository.Remove(genre);
        await _repository.SaveChangesAsync();
        return new GenreResult(GenreStatus.Ok);
    }

    private static GenreDto.GenreResponseDTO MapToDto(Genre genre)
    {
        return new GenreDto.GenreResponseDTO(
            genre.Id,
            genre.Name,
            genre.Artists.Count
        );
    }
}