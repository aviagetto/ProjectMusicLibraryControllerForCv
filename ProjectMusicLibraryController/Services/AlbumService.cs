using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _repository;

    public AlbumService(IAlbumRepository repository) =>
        _repository = repository;

    public async Task<AlbumDTO.AlbumResponseDto?> GetAlbumAsync(int id)
    {
        var album = await _repository.GetByIdAsync(id);
        return album is null ? null : MapToDto(album);
    }

    public async Task<List<AlbumDTO.AlbumResponseDto>> GetAllAlbumsAsync()
    {
        var albums = await _repository.GetAllAsync();
        return albums.Select(MapToDto).ToList();
    }

    public async Task<List<AlbumDTO.AlbumResponseDto>> GetAlbumsAsync()
    {
        var albums = await _repository.GetAllAsync();
        return albums.Select(MapToDto).ToList();
    }

    public async Task<AlbumDTO.AlbumResponseDto> CreateAlbumAsync(AlbumDTO.CreateAlbumRequestDTO request)
    {
        var album = new Album
        {
            Title = request.Title,
            ReleaseDate = request.ReleaseDate,
            ArtistId = request.ArtistId
        };
        await _repository.AddAsync(album);
        await _repository.SaveChangesAsync();
        return MapToDto(album);
    }

    public async Task<bool> UpdateAlbumAsync(int id, AlbumDTO.UpdateAlbumRequestDTO request)
    {
        var album = await _repository.GetByIdAsync(id);
        if (album is null)
            return false;
        if (request.Title is not null)
            album.Title = request.Title;
        if (request.ArtistId is not null)
            album.ArtistId = request.ArtistId.Value;
        if (request.ReleaseDate is not null)
            album.ReleaseDate = request.ReleaseDate.Value;

        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAlbumAsync(int id)
    {
        var album = await _repository.GetByIdAsync(id);
        if (album is null)
            return false;
        _repository.Remove(album);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static AlbumDTO.AlbumResponseDto MapToDto(Album album)
    {
        return new AlbumDTO.AlbumResponseDto(
            album.Id,
            album.Title,
            album.Artist.Name,
            album.Tracks.Select(t => t.Title).ToList(),
            album.ReleaseDate,
            album.ArtistId
        );
    }
}