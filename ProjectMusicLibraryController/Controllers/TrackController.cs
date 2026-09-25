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
public class TrackController : ApiControllerBase
{
    private readonly ITrackService _trackService;

    public TrackController(ITrackService trackService)
    {
        _trackService = trackService;
    }

    [HttpGet]   
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<List<TrackDTO.TrackResponseDTO>>> GetTracks()    {
        var result = await _trackService.GetAllTracksAsync();
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<TrackDTO.TrackResponseDTO>> GetTrack(int id)   {
        var dto = await _trackService.GetTrackAsync(id);
        return dto is null ? NotFoundProblem("Track not found") : Ok(dto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTrack(TrackDTO.TrackCreateRequestDTO request)
    {
        var dto = await _trackService.CreateTrackAsync(request);
        if (dto is null)
            return NotFoundProblem("Album not found");
        return CreatedAtAction(nameof(GetTrack), new { id = dto.Id }, dto);
    }

    [HttpPost("bulk")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BulkCreateTracks(List<TrackDTO.TrackCreateRequestDTO> request)
    {
        var result = await _trackService.CreateTracksAsync(request);
        if (result is null)
            return NotFoundProblem("One or more albums were not found");
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateTrack(int id, TrackDTO.TrackUpdateRequestDTO request)
    {
        var success = await _trackService.UpdateTrackAsync(id, request);
        return success ? NoContent() : NotFoundProblem("Track not found");
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTrack(int id)
    {
        var sucess = await _trackService.DeleteTrackAsync(id);
        return sucess ? NoContent() : NotFoundProblem("Track not found");
    }
}