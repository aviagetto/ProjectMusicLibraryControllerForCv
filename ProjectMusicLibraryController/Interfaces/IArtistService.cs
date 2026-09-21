using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IArtistService
{
    Task<ArtistDTO.ArtistResponseDto?> GetArtistAsync(int id);
    Task<List<ArtistDTO.ArtistResponseDto>> GetArtistsAsync();
    Task<ArtistDTO.ArtistResponseDto> CreateArtistAsync(ArtistDTO.CreateArtistRequestDto request);
    Task<bool> UpdateArtistAsync(int id, ArtistDTO.UpdateArtistRequestDto request);
    Task<bool> DeleteArtistAsync(int id);
}