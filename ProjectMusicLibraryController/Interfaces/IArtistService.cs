using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;

namespace ProjectMusicLibraryController.Interfaces;

public interface IArtistService
{
    Task<ArtistDto.ArtistResponseDto?> GetArtistAsync(int id);
    Task<List<ArtistDto.ArtistResponseDto>> GetArtistsAsync();
    Task<ArtistDto.ArtistResponseDto?> CreateArtistAsync(ArtistDto.CreateArtistRequestDto request);
    Task<ArtistResult> UpdateArtistAsync(int id, ArtistDto.UpdateArtistRequestDto request);
    Task<ArtistResult> DeleteArtistAsync(int id);
}
public record ArtistResult(ArtistStatus Status, string? Token = null);

public enum ArtistStatus
{
    Ok,
    NotFound,
    InvalidRequest,
    InvalidId,
    InvalidName,
    InvalidCountry,
}