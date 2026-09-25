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
    public async Task<ActionResult<GenreDTO.GenreResponseDTO>> GetGenre(int id)   {
        var dto = await _genreService.GetGenreAsync(id);
        return dto is null ? NotFoundProblem("Genre not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<GenreDTO.GenreResponseDTO>> GetGenres()
    {
        var result = await _genreService.GetAllGenresAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateGenre(GenreDTO.GenreCreateRequestDTO request)
    {
        var dto = await _genreService.CreateGenreAsync(request);
        return CreatedAtAction(nameof(GetGenre), new { id = dto.Id }, dto);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateGenre(int id, GenreDTO.GenreUpdateRequestDTO request)
    {
        var success = await _genreService.UpdateGenreAsync(id, request);
        return success ? NoContent() : NotFoundProblem("Genre not found");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGenre(int id)
    {
        var success = await _genreService.DeleteGenreAsync(id);
        return success ? NoContent() : NotFoundProblem("Genre not found");
    }
}