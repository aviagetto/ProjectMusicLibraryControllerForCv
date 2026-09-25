using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.Interfaces;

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
    public async Task<ActionResult<AlbumDTO.AlbumResponseDto>> GetAlbum(int id)
    {
        var dto = await _albumService.GetAlbumAsync(id);
        return dto is null ? NotFoundProblem("Album not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<List<AlbumDTO.AlbumResponseDto>>> GetAlbums()
    {
        var result = await _albumService.GetAllAlbumsAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreateAlbum(AlbumDTO.CreateAlbumRequestDTO request)
    {
        var dto = await _albumService.CreateAlbumAsync(request);
        return CreatedAtAction(nameof(GetAlbum), new { id = dto.Id }, dto);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateAlbum(int id, AlbumDTO.UpdateAlbumRequestDTO request)
    {
        var success = await _albumService.UpdateAlbumAsync(id, request);
        return success ? NoContent() : NotFoundProblem("Album not found");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteAlbum(int id)
    {
        var success = await _albumService.DeleteAlbumAsync(id);
        return success ? NoContent() : NotFoundProblem("Album not found");
    }
}