using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Data;

namespace ProjectMusicLibraryController;
[Authorize]
public class ArtistController : ApiControllerBase
{
    private readonly AppDbContext _context;

    public ArtistController(AppDbContext context)
    {
        _context = context;
    }
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<ArtistDTO.ArtistResponseDto>> GetArtist(int id)
    {
        var artist = await _context.Artists
            .Include(a => a.Albums)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (artist is null)
            return NotFoundProblem("Artist not found");

        var dto = new ArtistDTO.ArtistResponseDto(
            artist.Id,
            artist.Name,
            artist.Country,
            artist.Albums.Select(al => al.Title).ToList()
        );
        return Ok(dto);
    }
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArtistDTO.ArtistResponseDto>>> GetArtists()
    {
        var result = await _context.Artists
            .AsNoTracking()
            .Include(a => a.Albums)
            .Select(a => new ArtistDTO.ArtistResponseDto(
                a.Id,
                a.Name,
                a.Country,
                a.Albums.Select(al => al.Title).ToList()
                ))
            .AsQueryable()
            .ToListAsync();
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult> CreateArtist(
        ArtistDTO.CreateArtistRequestDto request)
    {
        var artist = new Artist
        {
            Name = request.Name,
            Country = request.Country
        };
        _context.Add(artist);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetArtist), new { id = artist.Id }, artist);    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateArtist(int id,
        ArtistDTO.UpdateArtistRequestDto request)
    {
        var artistExists = await _context.Artists.FindAsync(id);
        if (artistExists is null)
            return NotFoundProblem("Artist not found");
        artistExists.Name = request.Name;
        artistExists.Country = request.Country;
        _context.Update(artistExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArtist(int id)
    {
        var artistExists = await _context.Artists.FindAsync(id);
        if (artistExists is null)
            return NotFoundProblem("Artist not found");
        _context.Remove(artistExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }

}