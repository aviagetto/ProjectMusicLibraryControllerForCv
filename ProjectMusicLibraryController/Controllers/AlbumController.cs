using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.Data;

namespace ProjectMusicLibraryController.Controllers;
[Authorize]
public class AlbumController : ApiControllerBase
{

    private readonly AppDbContext _context;
    public AlbumController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<AlbumDTO.AlbumResponseDto>>> GetAllAlbums()
    {
        var result = await _context.Albums
            .AsNoTracking()
            .Include(t => t.Tracks)
            .Include(a => a.Artist)
            .Select(a => new AlbumDTO.AlbumResponseDto(
                    a.Id,
                    a.Title,
                    a.Artist.Name,
                    a.Tracks.Select(t => t.Title).ToList(),
                    a.ReleaseDate
                )
            ).ToListAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<AlbumDTO.AlbumResponseDto>> GetAlbumById(int id)
    {
        var album = await _context.Albums
            .Include(t => t.Tracks)
            .Include(a => a.Artist)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (album is null)
            return NotFoundProblem("Album not found");

        var dto = new AlbumDTO.AlbumResponseDto(
            album.Id,
            album.Title,
            album.Artist.Name,
            album.Tracks.Select(t => t.Title).ToList(),
            album.ReleaseDate
        );
        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAlbum(AlbumDTO.CreateAlbumRequestDTO request)
    {
        var artistExists = await _context.Artists.AnyAsync(a => a.Id == request.ArtistId);
        if (!artistExists)
            return NotFoundProblem("Artist not found");
        var album = new Album
        {   
            Title = request.Title,
            ReleaseDate = request.ReleaseDate,
            ArtistId = request.ArtistId
        };
        _context.Add(album);
        await _context.SaveChangesAsync();
        var responseDto = new AlbumDTO.AlbumResponseDto(
            album.Id, album.Title, 
            (await _context.Artists.FindAsync(album.ArtistId))!.Name,
            new List<string>(),
            album.ReleaseDate
        );
        return CreatedAtAction(nameof(GetAlbumById), new { id = album.Id }, responseDto);
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateAlbum(int id, AlbumDTO.UpdateAlbumRequestDTO request)
    {
        var albumExists = await _context.Albums.FindAsync(id);
        if (albumExists is null)
            return NotFoundProblem($"Album with id {id} was not found");

        var artistExists = await _context.Artists.AnyAsync(a => a.Id == request.ArtistId);
        if (!artistExists)
            return NotFoundProblem($"Artist with id {request.ArtistId} was not found");

        albumExists.Title = request.Title;
        albumExists.ReleaseDate = request.ReleaseDate;
        albumExists.ArtistId = request.ArtistId;
        _context.Update(albumExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAlbum(int id)
    {
        var albumExists = await _context.Albums.FindAsync(id);
        if (albumExists is null)
            return NotFoundProblem("Album not found");

        _context.Remove(albumExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}