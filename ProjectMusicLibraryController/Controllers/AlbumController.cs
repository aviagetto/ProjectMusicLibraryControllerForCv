using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Controllers;
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AlbumController : ApiControllerBase
{
    private readonly IAlbumService _albumService;

    public AlbumController(IAlbumService albumService)
    {
        _albumService = albumService;
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<AlbumDto.AlbumResponseDto>> GetAlbum(int id)
    {
        var dto = await _albumService.GetAlbumAsync(id);
        return dto is null ? NotFoundProblem("Album not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<List<AlbumDto.AlbumResponseDto>>> GetAlbums()
    {
        var result = await _albumService.GetAllAlbumsAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateAlbum(AlbumDto.CreateAlbumRequestDto request)
    {
        var dto = await _albumService.CreateAlbumAsync(request);
        return CreatedAtAction(nameof(GetAlbum), new { id = dto.Id }, dto);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateAlbum(int id, AlbumDto.UpdateAlbumRequestDto request)
    {
        
        var result = await _albumService.UpdateAlbumAsync(id, request);
        if (result.Status == AlbumStatus.InvalidArtistId)
            return BadRequestProblem("Invalid artist ID");
        if (result.Status == AlbumStatus.InvalidId)
            return BadRequestProblem("Invalid album ID");
        if (result.Status == AlbumStatus.InvalidRequest)
            return BadRequestProblem("Invalid request");
        if (result.Status == AlbumStatus.NotFound)
            return NotFoundProblem("Album not found");
        if (result.Status == AlbumStatus.ArtistNotFound)
            return BadRequestProblem("Artist not found");
        if (result.Status == AlbumStatus.InvalidTitle)
            return BadRequestProblem("Invalid title");
        if (result.Status == AlbumStatus.InvalidReleaseDate)
            return BadRequestProblem("Invalid release date");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAlbum(int id)
    {
        var result = await _albumService.DeleteAlbumAsync(id);
        if (result.Status == AlbumStatus.NotFound)
            return NotFoundProblem("Album not found");
        if (result.Status == AlbumStatus.ArtistNotFound)
            return BadRequestProblem("Artist not found");
        if (result.Status == AlbumStatus.InvalidTitle)
            return BadRequestProblem("Invalid title");
        if (result.Status == AlbumStatus.InvalidReleaseDate)
            return BadRequestProblem("Invalid release date");
        if (result.Status == AlbumStatus.InvalidId)
            return BadRequestProblem("Invalid album ID");
        return NoContent();
    }
}