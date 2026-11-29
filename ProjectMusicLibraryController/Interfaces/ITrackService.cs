using ProjectMusicLibraryController.DTOs;
namespace ProjectMusicLibraryController.Interfaces;

public interface ITrackService
{
    Task<TrackDto.TrackResponseDTO?> GetTrackAsync(int id);
    Task<List<TrackDto.TrackResponseDTO>> GetAllTracksAsync();
    Task<TrackDto.TrackResponseDTO?> CreateTrackAsync(TrackDto.TrackCreateRequestDTO request);
    Task<List<TrackDto.TrackResponseDTO>?> CreateTracksAsync(List<TrackDto.TrackCreateRequestDTO> request);
    Task<TrackResult> UpdateTrackAsync(int id, TrackDto.UpdateTrackRequestDto request);
    Task<TrackResult> DeleteTrackAsync(int id);
}
public record TrackResult(TrackStatus Status, string? Token = null);

public enum TrackStatus
{
    Ok,
    NotFound,
    InvalidTitle,
    InvalidAlbumId,
    InvalidRequest,
    InvalidId,
    AlbumNotFound,
    InvalidTrackNumber,
    InvalidDuration
}