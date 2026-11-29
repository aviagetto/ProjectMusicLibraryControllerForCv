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

    public async Task<TrackDto.TrackResponseDTO?> GetTrackAsync(int id)
    {
        var track = await _trackRepository.GetByIdAsync(id);
        return track is null ? null : MapToDto(track);
    }

    public async Task<List<TrackDto.TrackResponseDTO>> GetAllTracksAsync()
    {
        var tracks = await _trackRepository.GetAllAsync();
        return tracks.Select(MapToDto).ToList();
    }

    public async Task<TrackDto.TrackResponseDTO?> CreateTrackAsync(TrackDto.TrackCreateRequestDTO request)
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

    public async Task<List<TrackDto.TrackResponseDTO>?> CreateTracksAsync(List<TrackDto.TrackCreateRequestDTO> request)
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
        return tracks.Select(t => MapToDtoBulk(t, albumTitles[t.AlbumId.Value])).ToList();
    }

    public async Task<TrackResult> UpdateTrackAsync(int id, TrackDto.UpdateTrackRequestDto? request)
    {
        if (request is null)
            return new TrackResult(TrackStatus.InvalidRequest);
        if (id <= 0)
            return new TrackResult(TrackStatus.InvalidId);
        var track = await _trackRepository.GetByIdAsync(id);

        if (track is null)
            return new TrackResult(TrackStatus.NotFound);
        if (!request.Title.IsSpecified &&
            !request.AlbumId.IsSpecified &&
            !request.TrackNumber.IsSpecified &&
            !request.Duration.IsSpecified)
        {
            return new TrackResult(TrackStatus.Ok);
        }
        if (request.Title.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(request.Title.Value))
                return new TrackResult(TrackStatus.InvalidTitle);
        }

        if (request.AlbumId.IsSpecified)
        {
            if (request.AlbumId.Value == null ||
                request.AlbumId.Value <= 0)
                return new TrackResult(TrackStatus.InvalidAlbumId);

            var album = await _albumRepository.GetByIdAsync(request.AlbumId.Value.Value);
            if (album is null)
                return new TrackResult(TrackStatus.AlbumNotFound);
        }

        if (request.TrackNumber.IsSpecified)
        {
            if (request.TrackNumber.Value == null)
                return new TrackResult(TrackStatus.InvalidTrackNumber);

            if (request.TrackNumber.Value.Value < 1 ||
                request.TrackNumber.Value.Value > 999)
            {
                return new TrackResult(TrackStatus.InvalidTrackNumber);
            }
        }

        if (request.Duration.IsSpecified)
        {
            if (request.Duration.Value <= TimeSpan.Zero ||
                request.Duration.Value > new TimeSpan(1, 0, 0))
                return new TrackResult(TrackStatus.InvalidDuration);
        }

        if (request.Title.IsSpecified)
            track.Title = request.Title.Value;
        if (request.AlbumId.IsSpecified)
            track.AlbumId = Convert.ToInt32(request.AlbumId.Value);
        if (request.Duration.IsSpecified)
            track.Duration = request.Duration.Value;
        if (request.TrackNumber.IsSpecified)
            track.TrackNumber = request.TrackNumber.Value.Value;
        await _trackRepository.SaveChangesAsync();
        return new TrackResult(TrackStatus.Ok);
    }

    public async Task<TrackResult> DeleteTrackAsync(int id)
    {
        if (id <= 0)
            return new TrackResult(TrackStatus.InvalidId);
        var track = await _trackRepository.GetByIdAsync(id);
        if (track is null)
            return new TrackResult(TrackStatus.NotFound);
        _trackRepository.Remove(track);
        await _trackRepository.SaveChangesAsync();
        return new TrackResult(TrackStatus.Ok);
    }

    private static TrackDto.TrackResponseDTO? MapToDto(Track track)
    {
        return new TrackDto.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            track.Album?.Title
        );
    }

    private static TrackDto.TrackResponseDTO MapToDtoBulk(Track track, string albumTitle)
    {
        return new TrackDto.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            track.Album?.Title
        );
    }
}