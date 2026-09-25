using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;

namespace ProjectMusicLibraryController.Controllers;

[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RelationsController : ApiControllerBase
{
    private readonly AppDbContext _context;

    public RelationsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("{artistId}/genres/{genreId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddGenreToArtist(int artistId, int genreId)
    {
        var artist = await _context.Artists
            .Include(a => a.Genres)
            .ThenInclude(g => g.Artists)
            .FirstOrDefaultAsync(a => a.Id == artistId);
        if (artist is null)
            return NotFoundProblem($"Artist with id {artistId} was not found");

        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Id == genreId);
        if (genre is null)
            return NotFoundProblem($"Genre with id {genreId} was not found");

        var isLinked = artist.Genres.Any(g => g.Id == genreId);
        if (isLinked)
            return ConflictProblem($"Genre with id {genreId} is already linked to artist {artistId}");

        artist.Genres.Add(genre);
        await _context.SaveChangesAsync();

        var genreDtos = artist.Genres
            .Select(g => new GenreDTO.GenreResponseDTO(g.Id, g.Name, g.Artists.Count))
            .ToList();
        return Ok(genreDtos);
    }

    [HttpDelete("{artistId}/genres/{genreId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveGenreFromArtist(int artistId, int genreId)
    {
        var artist = await _context.Artists
            .Include(a => a.Genres)
            .ThenInclude(g => g.Artists)
            .FirstOrDefaultAsync(a => a.Id == artistId);
        if (artist is null)
            return NotFoundProblem($"Artist with id {artistId} was not found");
        var genre = await _context.Genres.FirstOrDefaultAsync(g => g.Id == genreId);
        if (genre is null)
            return NotFoundProblem($"Genre with id {genreId} was not found");

        var isLinked = artist.Genres.Any(g => g.Id == genreId);
        if (!isLinked)
            return NotFoundProblem($"Genre with id {genreId} is not linked to artist {artistId}");

        artist.Genres.Remove(genre);
        await _context.SaveChangesAsync();
        var genreDtos = artist.Genres
            .Select(g => new GenreDTO.GenreResponseDTO(g.Id, g.Name, g.Artists.Count))
            .ToList();
        return Ok(genreDtos);
    }

    [HttpGet("{artistId}/genres")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> GetGenreForArtist(int artistId)
    {
        var artist = await _context.Artists
            .Include(a => a.Genres)
            .ThenInclude(g => g.Artists)
            .FirstOrDefaultAsync(a => a.Id == artistId);
        if (artist is null)
            return NotFoundProblem($"Artist with id {artistId} was not found");
        var genreDtos = artist.Genres
            .Select(g => new GenreDTO.GenreResponseDTO(g.Id, g.Name, g.Artists.Count))
            .ToList();
        return Ok(genreDtos);
    }
}