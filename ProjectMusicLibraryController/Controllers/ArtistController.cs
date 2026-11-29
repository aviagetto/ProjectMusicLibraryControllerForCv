using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Controllers.Base;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Constants;
using ProjectMusicLibraryController.Interfaces;
using ProjectMusicLibraryController.DTOs;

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
    public async Task<ActionResult<ArtistDto.ArtistResponseDto>> GetArtist(int id)
    {
        var dto = await _artistService.GetArtistAsync(id);
        return dto is null ? NotFoundProblem("Artist not found") : Ok(dto);
    }

    [HttpGet]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<List<ArtistDto.ArtistResponseDto>>> GetArtists()
    {
        var result = await _artistService.GetArtistsAsync();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> CreateArtist(ArtistDto.CreateArtistRequestDto request)
    {
        var dto = await _artistService.CreateArtistAsync(request);
        return CreatedAtAction(nameof(GetArtist), new { id = dto.Id }, dto);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateArtist(int id, ArtistDto.UpdateArtistRequestDto request)
    {
        var result =  await _artistService.UpdateArtistAsync(id, request);
        if (result.Status == ArtistStatus.NotFound)
            return NotFoundProblem("Album not found");
        if (result.Status == ArtistStatus.InvalidId)
            return BadRequestProblem("Invalid Id");
        if(result.Status == ArtistStatus.InvalidRequest)
            return BadRequestProblem("Invalid request");
        if (result.Status == ArtistStatus.InvalidName)
            return BadRequestProblem("Invalid title");
        if (result.Status == ArtistStatus.InvalidCountry)
            return BadRequestProblem("Invalid release date");
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteArtist(int id)
    {
        var result = await _artistService.DeleteArtistAsync(id);
        
        if (result.Status == ArtistStatus.InvalidId)
            return BadRequestProblem("Invalid artist ID");
        if (result.Status == ArtistStatus.NotFound)
            return NotFoundProblem("Album not found");
        if (result.Status == ArtistStatus.InvalidName)
            return BadRequestProblem("Invalid title");
        if (result.Status == ArtistStatus.InvalidCountry)
            return BadRequestProblem("Invalid release date");
        return NoContent();
    }
}