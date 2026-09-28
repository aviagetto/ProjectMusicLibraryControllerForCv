using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.DTOs;
using Microsoft.EntityFrameworkCore;
using ProjectMusicLibraryController.Data;
using ProjectMusicLibraryController.Services;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Controllers;

[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RelationsController : ApiControllerBase
{
    private readonly IRelationsService _relationsService;

    public RelationsController(IRelationsService relationsService)
    {
        _relationsService = relationsService;
    }

    [HttpPost("{artistId}/genres/{genreId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddGenreToArtist(int artistId, int genreId)
    {
        var result = await _relationsService.AddGenreToArtistAsync(artistId, genreId);
        if (result.Status == RelationsStatus.ArtistNotFound)
            return NotFoundProblem("Artist not found");
        else if (result.Status == RelationsStatus.GenreNotFound)
            return NotFoundProblem("Genre not found");
        else if (result.Status == RelationsStatus.AlreadyLinked)
            return ConflictProblem("Already linked");
        else
            return Ok(result);
        // тут разбери result.Status по каждому кейсу (ArtistNotFound → NotFoundProblem, AlreadyLinked → ConflictProblem, Ok → Ok(result.Data))

        // остальные два метода — по аналогии
    }

    [HttpDelete("{artistId}/genres/{genreId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveGenreFromArtistAsync(int artistId, int genreId)
    {
        var result = await _relationsService.RemoveGenreFromArtistAsync(artistId, genreId);
        if (result.Status == RelationsStatus.ArtistNotFound)
            return NotFoundProblem("Artist not found");
        else if (result.Status == RelationsStatus.GenreNotFound)
            return NotFoundProblem("Genre not found");
        else if (result.Status == RelationsStatus.NotLinked)
            return ConflictProblem("Relation for these entities does not exists");
        else
            return Ok(result);
    }

    [HttpGet("{artistId}/genres")]
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> GetGenresForArtistAsync(int artistId)
    {
        var result = await _relationsService.GetGenresForArtistAsync(artistId);
        if (result.Status == RelationsStatus.ArtistNotFound)
            return NotFoundProblem("Artist not found");
        else
            return Ok(result.Data);
    }
}