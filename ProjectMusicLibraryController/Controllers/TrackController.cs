using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Controllers.Base;
using Asp.Versioning;
using ProjectMusicLibraryController.Interfaces;
namespace ProjectMusicLibraryController.Controllers;

[Authorize]
[ApiVersion("1.0")]
[ApiController]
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
    public async Task<ActionResult<List<TrackDto.TrackResponseDTO>>> GetTracks()    {
        var result = await _trackService.GetAllTracksAsync();
        return Ok(result);
    }
    
    [HttpGet("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<ActionResult<TrackDto.TrackResponseDTO>> GetTrack(int id)   {
        var dto = await _trackService.GetTrackAsync(id);
        return dto is null ? NotFoundProblem("Track not found") : Ok(dto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTrack(TrackDto.TrackCreateRequestDTO request)
    {
        var dto = await _trackService.CreateTrackAsync(request);
        if (dto is null)
            return NotFoundProblem("Album not found");
        return CreatedAtAction(nameof(GetTrack), new { id = dto.Id }, dto);
    }

    [HttpPost("bulk")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> BulkCreateTracks(List<TrackDto.TrackCreateRequestDTO> request)
    {
        var result = await _trackService.CreateTracksAsync(request);
        if (result is null)
            return NotFoundProblem("One or more albums were not found");
        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpPatch("{id}")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> UpdateTrack(int id, TrackDto.UpdateTrackRequestDto request)
    {
        var result = await _trackService.UpdateTrackAsync(id, request);
        if (result.Status == TrackStatus.NotFound)
            return NotFoundProblem("Track not found");
        if (result.Status == TrackStatus.InvalidId)
            return BadRequestProblem("Invalid Id");
        if (result.Status == TrackStatus.InvalidAlbumId)
            return BadRequestProblem("Invalid album id");
        if (result.Status == TrackStatus.InvalidRequest)
            return BadRequestProblem("Invalid request");
        if (result.Status == TrackStatus.InvalidTitle)
            return BadRequestProblem("Invalid title");
        if (result.Status == TrackStatus.InvalidDuration)
            return BadRequestProblem("Invalid duration");
        if (result.Status == TrackStatus.InvalidTrackNumber)
            return BadRequestProblem("Invalid track number");
        if (result.Status == TrackStatus.AlbumNotFound)
            return BadRequestProblem("Album not found");
        return NoContent();    
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTrack(int id)
    {
        var result = await _trackService.DeleteTrackAsync(id);
        if (result.Status == TrackStatus.NotFound)
            return NotFoundProblem("Track not found");
        if (result.Status == TrackStatus.InvalidTitle)
            return BadRequestProblem("Invalid title");
        if (result.Status == TrackStatus.InvalidDuration)
            return BadRequestProblem("Invalid duration");
        if (result.Status == TrackStatus.InvalidTrackNumber)
            return BadRequestProblem("Invalid track number");
        if (result.Status == TrackStatus.AlbumNotFound)
            return BadRequestProblem("Album not found");
        if (result.Status == TrackStatus.InvalidId)
            return BadRequestProblem("Invalid track ID");
        return NoContent(); 
    }
}