using ProjectMusicLibraryController.DTOs;
namespace ProjectMusicLibraryController.Interfaces;

public interface ITrackService
{
    Task<TrackDTO.TrackResponseDTO?> GetTrackAsync(int id);
    Task<List<TrackDTO.TrackResponseDTO>> GetAllTracksAsync();
    Task<TrackDTO.TrackResponseDTO?> CreateTrackAsync(TrackDTO.TrackCreateRequestDTO request);
    Task<List<TrackDTO.TrackResponseDTO>?> CreateTracksAsync(List<TrackDTO.TrackCreateRequestDTO> request);
    Task<bool> UpdateTrackAsync(int id, TrackDTO.TrackUpdateRequestDTO request);
    Task<bool> DeleteTrackAsync(int id);
}