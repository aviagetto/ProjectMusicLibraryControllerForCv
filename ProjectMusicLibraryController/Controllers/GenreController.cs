using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Controllers.Base;
using Asp.Versioning;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Controllers;

[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class GenreController : ApiControllerBase
{
    private readonly IGenreService _genreService;

    public GenreController(IGenreService genreService)
    {
        _genreService = genreService;
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<GenreDto.GenreResponseDTO>> GetGenre(int id)   {
        var dto = await _genreService.GetGenreAsync(id);
        return dto is null ? NotFoundProblem("Genre not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<GenreDto.GenreResponseDTO>> GetGenres()
    {
        var result = await _genreService.GetAllGenresAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateGenre(GenreDto.GenreCreateRequestDTO request)
    {
        var dto = await _genreService.CreateGenreAsync(request);
        if (dto is null)
            return ConflictProblem("Genre not found");
        return CreatedAtAction(nameof(GetGenre), new { id = dto?.Id }, dto);
    }
    [HttpPatch("{id}")]
    
    public async Task<IActionResult> UpdateGenre(
        int id,
        GenreDto.GenreUpdateRequestDto request)
    {
        if (id <= 0)
            return BadRequestProblem("Invalid id");

        if (request is null)
            return BadRequestProblem("Invalid request");

        var result = await _genreService.UpdateGenreAsync(id, request);

        if (result.Status == GenreStatus.NotFound)
            return NotFoundProblem("Genre not found");

        if (result.Status == GenreStatus.InvalidRequest)
            return BadRequestProblem("Invalid request");

        if (result.Status == GenreStatus.InvalidId)
            return BadRequestProblem("Invalid id");

        if (result.Status == GenreStatus.InvalidName)
            return BadRequestProblem("Invalid name");

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        if (id <= 0)
            return BadRequestProblem("Invalid id");
        var result = await _genreService.DeleteGenreAsync(id);
        if (result.Status == GenreStatus.NotFound)
            return NotFoundProblem("Genre not found");
        if (result.Status == GenreStatus.InvalidName)
            return BadRequestProblem("Invalid name");
        return NoContent();
    }
}