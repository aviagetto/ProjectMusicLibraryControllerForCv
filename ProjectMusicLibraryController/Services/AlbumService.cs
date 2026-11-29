using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _albumRepository;
    private readonly IArtistRepository _artistRepository;

    public AlbumService(IAlbumRepository albumRepository, IArtistRepository artistRepository)
    {
        _albumRepository = albumRepository;
        _artistRepository = artistRepository;
    }


    public async Task<AlbumDto.AlbumResponseDto?> GetAlbumAsync(int id)
    {
        var album = await _albumRepository.GetByIdAsync(id);
        return album is null ? null : MapToDto(album);
    }

    public async Task<List<AlbumDto.AlbumResponseDto>> GetAllAlbumsAsync()
    {
        var albums = await _albumRepository.GetAllAsync();
        return albums.Select(MapToDto).ToList();
    }

    public async Task<AlbumDto.AlbumResponseDto?> CreateAlbumAsync(
        AlbumDto.CreateAlbumRequestDto request)
    {
        if (request is null)
            throw new ArgumentNullException(nameof(request));
        var album = new Album();
        if (request.Title is null)
            throw new ArgumentNullException(nameof(request.Title));
        if (!string.IsNullOrWhiteSpace(request.Title))
            album.Title = request.Title;
        else
            throw new ArgumentException(nameof(request.Title));
        if (request.ArtistId > 0)
        {
            var result = await _artistRepository.GetByIdAsync(request.ArtistId);
            if (result is null)
                throw new ArgumentException(nameof(request.ArtistId));
            album.ArtistId = result.Id;
        }
        else
            throw new ArgumentOutOfRangeException(nameof(request.ArtistId));

        if (request.ReleaseDate.Year > DateTime.Now.Year
            || request.ReleaseDate.Year <= 1900)
            throw new ArgumentOutOfRangeException(nameof(request.ReleaseDate));
        else
            album.ReleaseDate = request.ReleaseDate;

        await _albumRepository.AddAsync(album);
        await _albumRepository.SaveChangesAsync();
        var createdAlbum = await _albumRepository.GetByIdAsync(album.Id);
        if (createdAlbum is null)
            throw new InvalidOperationException(
                "Created album could not be retrieved.");
        return MapToDto(createdAlbum);
    }

    public async Task<AlbumResult> UpdateAlbumAsync(int id, AlbumDto.UpdateAlbumRequestDto? request)
    {
        if (request is null)
            return new AlbumResult(AlbumStatus.InvalidRequest);
        if (id <= 0)
            return new AlbumResult(AlbumStatus.InvalidId);
        var album = await _albumRepository.GetByIdAsync(id);
        if (album is null)
            return new AlbumResult(AlbumStatus.NotFound);
        if (!request.Title.IsSpecified &&
            !request.ArtistId.IsSpecified &&
            !request.ReleaseDate.IsSpecified)
        {
            return new AlbumResult(AlbumStatus.Ok);
        }
        if (request.Title.IsSpecified)
        {
            if (string.IsNullOrWhiteSpace(request.Title.Value))
                return new AlbumResult(AlbumStatus.InvalidTitle);
        }

        if (request.ReleaseDate.IsSpecified &&
            request.ReleaseDate.Value.HasValue)
        {
            if (request.ReleaseDate.Value.Value <= new DateTime(1900, 1, 1) ||
                request.ReleaseDate.Value.Value > DateTime.Today)
            {
                return new AlbumResult(AlbumStatus.InvalidReleaseDate);
            }
        }

        if (request.ArtistId.IsSpecified)
        {
            if (request.ArtistId.Value == null ||
                request.ArtistId.Value <= 0)
                return new AlbumResult(AlbumStatus.InvalidArtistId);

            var artist = await _artistRepository.GetByIdAsync(
                Convert.ToInt32(request.ArtistId.Value)
            );

            if (artist is null)
                return new AlbumResult(AlbumStatus.ArtistNotFound);
        }

        if (request.Title.IsSpecified)
            album.Title = request.Title.Value;

        if (request.ArtistId.IsSpecified)
            album.ArtistId = request.ArtistId.Value;

        if (request.ReleaseDate.IsSpecified)
            album.ReleaseDate = request.ReleaseDate.Value;
        await _albumRepository.SaveChangesAsync();
        return new AlbumResult(AlbumStatus.Ok);
    }

    public async Task<AlbumResult> DeleteAlbumAsync(int id)
    {
        if (id <= 0)
            return new AlbumResult(AlbumStatus.InvalidId);

        var album = await _albumRepository.GetByIdAsync(id);

        if (album is null)
            return new AlbumResult(AlbumStatus.NotFound);

        _albumRepository.Remove(album);
        await _albumRepository.SaveChangesAsync();

        return new AlbumResult(AlbumStatus.Ok);
    }

    private static AlbumDto.AlbumResponseDto MapToDto(Album album)
    {
        return new AlbumDto.AlbumResponseDto(
            album.Id,
            album.Title,
            album.Artist.Name,
            album.Tracks.Select(t => t.Title).ToList(),
            album.ReleaseDate,
            album.ArtistId
        );
    }
}