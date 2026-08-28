using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Controllers.Base;

namespace ProjectMusicLibraryController.Controllers;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
[Authorize]
public class TrackController : ApiControllerBase
{
    private readonly AppDbContext _context;
    public TrackController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<TrackDTO.TrackResponseDTO>>> GetTracks()
    {
        var result = await _context.Tracks
            .AsNoTracking()
            .Include(a => a.Album)
            .Select(b => new TrackDTO.TrackResponseDTO(
                b.Id,
                b.Title,
                b.Duration,
                b.TrackNumber,
                b.AlbumId,
                b.Album.Title
            ))
            .ToListAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TrackDTO.TrackResponseDTO>> GetTrack(int id)
    {
        var track = await _context.Tracks
            .AsNoTracking()
            .Include(a => a.Album)
            .FirstOrDefaultAsync(i => i.Id == id);
        if(track is null)
            return NotFoundProblem("Track not found");
        var dto = new TrackDTO.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            track.Album.Title
        );
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateTrack(TrackDTO.TrackCreateRequestDTO request)
    {
        var albumExists = await _context.Albums.AnyAsync(a => a.Id == request.AlbumId);
        if (!albumExists)
            return NotFoundProblem("Album not found");
        var track = new Track
        {
            Title = request.Title,
            AlbumId = request.AlbumId,
            TrackNumber = request.TrackNumber,
            Duration = request.Duration,
        };
        _context.Add(track);
        await _context.SaveChangesAsync();
        var albumTitle = (await _context.Albums.FindAsync(track.AlbumId))!.Title;
        var responseDto = new TrackDTO.TrackResponseDTO(
            track.Id,
            track.Title,
            track.Duration,
            track.TrackNumber,
            track.AlbumId,
            albumTitle
        );
        return CreatedAtAction(nameof(GetTrack), new { id = track.Id }, responseDto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateTrack(int id, TrackDTO.TrackUpdateRequestDTO request)
    {
        var trackExists = await _context.Tracks.FindAsync(id);
        if (trackExists is null)
            return NotFoundProblem("Track not found");
        trackExists.Title = request.Title;
        trackExists.TrackNumber = request.TrackNumber;
        trackExists.Duration = request.Duration;
        trackExists.AlbumId = request.AlbumId;
        _context.Update(trackExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrack(int id)
    {
        var trackExists = await _context.Tracks.FindAsync(id);
        if (trackExists is null)
            return NotFoundProblem("Track not found");
        _context.Remove(trackExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}