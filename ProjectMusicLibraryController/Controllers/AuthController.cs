using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.DTOs;
using Microsoft.AspNetCore.Authorization;
using ProjectMusicLibraryController.Interfaces;


namespace ProjectMusicLibraryController.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) =>
        _authService = authService;


    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(AuthDTO.RegisterRequestDTO registerRequest)
    {
        var dto = await _authService.RegisterUserAsync(registerRequest);
        if (dto.Status == AuthStatus.UsernameTaken)
            return ConflictProblem($"Username '{registerRequest.Username}' is already taken");
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthDTO.LoginRequestDTO loginRequest)
    {
        var dto = await _authService.LoginAsync(loginRequest);
        if (dto.Status == AuthStatus.InvalidCredentials)
            return UnauthorizedProblem("Invalid credentials");
        return Ok(new {token = dto.Token});
    }

    [HttpPatch("users/{id}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUserRole(int id, AuthDTO.UpdateRoleRequestDTO updateRequest)
    {
        var dto = await _authService.UpdateRoleAsync(updateRequest, id);
        if (dto.Status == AuthStatus.UserNotFound)
            return NotFoundProblem("User not found");
        if (dto.Status == AuthStatus.InvalidRole)
            return BadRequestProblem("Invalid role");
        return NoContent();
    }
}