using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Constants;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Interfaces;
namespace ProjectMusicLibraryController.Controllers;

[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ArtistController : ApiControllerBase
{
    private readonly IArtistService _artistService;

    public ArtistController(IArtistService artistService)
    {
        _artistService = artistService;
    }
    
    [HttpGet("{id}")]
    [Authorize(Roles="User,Admin")]
    public async Task<ActionResult<ArtistDTO.ArtistResponseDto>> GetArtist(int id)
    {
        var dto = await _artistService.GetArtistAsync(id);
        return dto is null ? NotFoundProblem("Artist not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<List<ArtistDTO.ArtistResponseDto>>> GetArtists()
    {
        var result = await _artistService.GetArtistsAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> CreateArtist(ArtistDTO.CreateArtistRequestDto request)
    {
        var dto = await _artistService.CreateArtistAsync(request);
        return CreatedAtAction(nameof(GetArtist), new { id = dto.Id }, dto);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateArtist(int id, ArtistDTO.UpdateArtistRequestDto request)
    {
        var success = await _artistService.UpdateArtistAsync(id, request);
        return success ? NoContent() : NotFoundProblem("Artist not found");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteArtist(int id)
    {
        var success = await _artistService.DeleteArtistAsync(id);
        return success ? NoContent() : NotFoundProblem("Artist not found");
    }
}