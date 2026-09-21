// Services/ArtistService.cs
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Repositories;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class ArtistService : IArtistService
{
    private readonly IArtistRepository _repository;

    public ArtistService(IArtistRepository repository)
    {
        _repository = repository;
    }

    public async Task<ArtistDTO.ArtistResponseDto?> GetArtistAsync(int id)
    {
        var artist = await _repository.GetByIdAsync(id);
        return artist is null ? null : MapToDto(artist);
    }

    public async Task<List<ArtistDTO.ArtistResponseDto>> GetArtistsAsync()
    {
        var artists = await _repository.GetAllAsync();
        return artists.Select(MapToDto).ToList();
    }

    public async Task<ArtistDTO.ArtistResponseDto> CreateArtistAsync(ArtistDTO.CreateArtistRequestDto request)
    {
        var artist = new Artist
        {
            Name = request.Name,
            Country = request.Country
        };
        await _repository.AddAsync(artist);
        await _repository.SaveChangesAsync();
        return MapToDto(artist);
    }

    public async Task<bool> UpdateArtistAsync(int id, ArtistDTO.UpdateArtistRequestDto request)
    {
        var artist = await _repository.GetByIdAsync(id);
        if (artist is null)
            return false;

        if (request.Name is not null)
            artist.Name = request.Name;
        if (request.Country is not null)
            artist.Country = request.Country;

        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteArtistAsync(int id)
    {
        var artist = await _repository.GetByIdAsync(id);
        if (artist is null)
            return false;

        _repository.Remove(artist);
        await _repository.SaveChangesAsync();
        return true;
    }

    private static ArtistDTO.ArtistResponseDto MapToDto(Artist artist)
    {
        return new ArtistDTO.ArtistResponseDto(
            artist.Id,
            artist.Name,
            artist.Country,
            artist.Albums.Select(al => al.Title).ToList()
        );
    }
}