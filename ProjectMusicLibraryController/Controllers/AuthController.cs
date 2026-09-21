using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProjectMusicLibraryController.Controllers.Base;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Constants;
using ProjectMusicLibraryController.Data;
using Microsoft.AspNetCore.Authorization;

namespace ProjectMusicLibraryController.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser(AuthDTO.RegisterRequestDTO registerRequest)
    {
        var userExists = await _context.Users.AnyAsync(u => u.Username == registerRequest.Username.ToLower());
        if (userExists)
        {
            return ConflictProblem("User already exists");
        }

        var user = new User { Username = registerRequest.Username.ToLower() };
        var passwordHasher = new PasswordHasher<User>();
        user.PasswordHash = passwordHasher.HashPassword(user, registerRequest.Password);

        _context.Add(user);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthDTO.LoginRequestDTO loginRequest)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginRequest.Username.ToLower());
        if (user == null)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid credentials");
        PasswordHasher<User> hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);
        if (result == PasswordVerificationResult.Failed)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid credentials");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: cred
        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new
            { token = tokenString }
        );
    }

    [HttpPatch("users/{id}/role")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> UpdateUserRole(int id, AuthDTO.UpdateRoleRequestDTO request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user is null)
            return NotFoundProblem($"User with id {id} was not found");

        if (request.Role != Roles.Admin && request.Role != Roles.User)
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid role",
                Detail = $"Role must be either {Roles.Admin} or {Roles.User}",
                Status = StatusCodes.Status400BadRequest
            });

        user.Role = request.Role;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}