using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class ArtistService : IArtistService
{
    private readonly IArtistRepository _repository;

    public ArtistService(IArtistRepository repository)
    {
        _repository = repository;
    }

    public async Task<ArtistDto.ArtistResponseDto?> GetArtistAsync(int id)
    {
        var artist = await _repository.GetByIdAsync(id);
        return artist is null ? null : MapToDto(artist);
    }

    public async Task<List<ArtistDto.ArtistResponseDto>> GetArtistsAsync()
    {
        var artists = await _repository.GetAllAsync();
        return artists.Select(MapToDto).ToList();
    }

    public async Task<ArtistDto.ArtistResponseDto> CreateArtistAsync(ArtistDto.CreateArtistRequestDto request)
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

    public async Task<ArtistResult> UpdateArtistAsync(int id, ArtistDto.UpdateArtistRequestDto? request)
    {
        if (request is null)
            return new ArtistResult(ArtistStatus.InvalidRequest);
        if (id <= 0)
            return new ArtistResult(ArtistStatus.InvalidId);
        var artist = await _repository.GetByIdAsync(id);
        
        if (artist is null)
            return new ArtistResult(ArtistStatus.NotFound);
        if (!request.Name.IsSpecified &&
            !request.Country.IsSpecified)
        {
            return new ArtistResult(ArtistStatus.Ok);
        }
        if (request.Name.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(request.Name.Value))
                return new ArtistResult(ArtistStatus.InvalidName);
        }

        if (request.Country.IsSpecified)
        {
            if (request.Country.Value != null &&
                string.IsNullOrWhiteSpace(request.Country.Value))
            {
                return new ArtistResult(ArtistStatus.InvalidCountry);
            }
        }
        if (request.Name.IsSpecified)
            artist.Name = request.Name.Value;

        if (request.Country.IsSpecified)
            artist.Country = request.Country.Value;
        await _repository.SaveChangesAsync();
        return new ArtistResult(ArtistStatus.Ok);
    }

    public async Task<ArtistResult> DeleteArtistAsync(int id)
    {
        
        if (id <= 0)
            return new ArtistResult(ArtistStatus.InvalidId);
        var artist = await _repository.GetByIdAsync(id);
        if (artist is null)
            return new ArtistResult(ArtistStatus.NotFound);
        
        _repository.Remove(artist);
        await _repository.SaveChangesAsync();
        return new ArtistResult(ArtistStatus.Ok);
    }

    private static ArtistDto.ArtistResponseDto MapToDto(Artist artist)
    {
        return new ArtistDto.ArtistResponseDto(
            artist.Id,
            artist.Name,
            artist.Country,
            artist.Albums.Select(al => al.Title).ToList()
        );
    }
}