using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.Data;
namespace ProjectMusicLibraryController.Controllers;
[Authorize]
public class GenreController : ApiControllerBase
{

    public readonly AppDbContext _context;
    public GenreController(AppDbContext context)
    {
        _context = context;
    }
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<GenreDTO.GenreResponseDTO>>> GetAllGenres()
    {
        var result = await _context.Genres
            .AsNoTracking()
            .Include(a => a.Artists)
            .Select(g => new GenreDTO.GenreResponseDTO(
                    g.Id,
                    g.Name,
                    g.Artists.Count
                )
            ).ToListAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<GenreDTO.GenreResponseDTO>> GetGenre(int id)
    {
        var genre = await _context.Genres
            .AsNoTracking()
            .Include(a => a.Artists)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (genre is null)
            return NotFoundProblem("Genre not found");
        var dto = new GenreDTO.GenreResponseDTO(
            genre.Id,
            genre.Name,
            genre.Artists.Count);
        return Ok(dto);
    }
    [HttpPost]
    public async Task<IActionResult> CreateGenre(GenreDTO.GenreCreateRequestDTO request)
    {
        var genre = new Genre { Name = request.Name };
        _context.Add(genre);
        await _context.SaveChangesAsync();

        var responseDto = new GenreDTO.GenreResponseDTO(genre.Id, genre.Name, 0);
        return CreatedAtAction(nameof(GetGenre), new { id = genre.Id }, responseDto);
    }
    [HttpPatch("{id}")]
    public async Task<IActionResult> UpdateGenre(int id, GenreDTO.GenreUpdateRequestDTO request)
    {
        var genreExists = await _context.Genres.FindAsync(id);
        if (genreExists is null)
            return NotFoundProblem("Genre not found");
        genreExists.Name = request.Name;
        _context.Update(genreExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        var genreExists = await _context.Genres.FindAsync(id);
        if (genreExists is null)
            return NotFoundProblem("Genre not found");
        _context.Remove(genreExists);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}