using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class TrackService : ITrackService
{
    private readonly ITrackRepository _trackRepository;
    private readonly IAlbumRepository _albumRepository;

    public TrackService(ITrackRepository trackRepository, IAlbumRepository albumRepository)
    {
         _trackRepository = trackRepository;
         _albumRepository = albumRepository;
    }

    public async Task<TrackDTO.TrackResponseDTO?> GetTrackAsync(int id)
    {
        var track = await _trackRepository.GetByIdAsync(id);
        return track is null ? null : MapToDto(track);
    }

    public async Task<List<TrackDTO.TrackResponseDTO>> GetAllTracksAsync()
    {
        var tracks = await _trackRepository.GetAllAsync();
        return tracks.Select(MapToDto).ToList();
    }

    public async Task<TrackDTO.TrackResponseDTO?> CreateTrackAsync(TrackDTO.TrackCreateRequestDTO request)
    {
        var album = await _albumRepository.GetByIdAsync(request.AlbumId);
        if (album is null)
            return null;

        var track = new Track
        {
            Title = request.Title,
            AlbumId = request.AlbumId,
            TrackNumber = request.TrackNumber,
            Duration = request.Duration
        };
        await _trackRepository.AddAsync(track);
        await _trackRepository.SaveChangesAsync();

        return MapToDtoBulk(track, album.Title);
    }

    public async Task<List<TrackDTO.TrackResponseDTO>?> CreateTracksAsync(List<TrackDTO.TrackCreateRequestDTO> request)
    {
        var albumIds = request.Select(t => t.AlbumId).Distinct().ToList();
        var albumTitles = await _albumRepository.GetExistingAlbumTitlesAsync(albumIds);
        if (albumTitles.Count != albumIds.Count)
            return null;
        var tracks = request.Select(t => new Track
        {
            Title = t.Title,
            AlbumId = t.AlbumId,
            TrackNumber = t.TrackNumber,
            Duration = t.Duration
        }).ToList();
        await _trackRepository.AddRangeAsync(tracks);
        await _trackRepository.SaveChangesAsync(); 
        return tracks.Select(t => MapToDtoBulk(t, albumTitles[t.AlbumId])).ToList();
    }
    public async Task<bool> UpdateTrackAsync(int id, TrackDTO.TrackUpdateRequestDTO request)
    {
        var track = await _trackRepository.GetByIdAsync(id);
        if (track is null)
            return false;

        if (request.AlbumId is not null)
        {
            var album = await _albumRepository.GetByIdAsync(request.AlbumId.Value);
            if (album is null)
                return false;   
            track.AlbumId = request.AlbumId.Value;
        }

        if (request.Title is not null)
            track.Title = request.Title;
        if (request.TrackNumber is not null)
            track.TrackNumber = request.TrackNumber.Value;
        if (request.Duration is not null)
            track.Duration = request.Duration.Value;

        await _trackRepository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteTrackAsync(int id)
    {
        var track = await _trackRepository.GetByIdAsync(id);
        if (track is null)
            return false;
        _trackRepository.Remove(track);
        await _trackRepository.SaveChangesAsync();
        return true;
    }

    private static TrackDTO.TrackResponseDTO? MapToDto(Track track)
    {
        return new TrackDTO.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            track.Album.Title
        );
    }

    private static TrackDTO.TrackResponseDTO MapToDtoBulk(Track track, string albumTitle)
    {
        return new TrackDTO.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            albumTitle
        );
    }
}