using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ProjectMusicLibraryController.Constants;
using ProjectMusicLibraryController.DTOs;
using ProjectMusicLibraryController.Entities;
using ProjectMusicLibraryController.Interfaces;

namespace ProjectMusicLibraryController.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IAuthRepository authRepository, IConfiguration configuration)
    {
        _authRepository = authRepository;
        _configuration = configuration;
    }

    public async Task<AuthResult> RegisterUserAsync(AuthDTO.RegisterRequestDTO registerRequest)
    {
        var userExists = await _authRepository.GetUserByUsernameAsync(registerRequest.Username.ToLower());
        if (userExists != null)
            return new AuthResult(AuthStatus.UsernameTaken);
        var user = new User { Username = registerRequest.Username.ToLower() };
        var passwordHasher = new PasswordHasher<User>();
        user.PasswordHash = passwordHasher.HashPassword(user, registerRequest.Password);

        await _authRepository.AddAsync(user);
        return new AuthResult(AuthStatus.Ok);
    }

    public async Task<AuthResult> LoginAsync(AuthDTO.LoginRequestDTO loginRequest)
    {
        var user = await _authRepository.GetUserByUsernameAsync(loginRequest.Username.ToLower());
        if (user == null)
            return new AuthResult(AuthStatus.InvalidCredentials);
        PasswordHasher<User> hasher = new PasswordHasher<User>();
        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, loginRequest.Password);
        if (result == PasswordVerificationResult.Failed)
            return new AuthResult(AuthStatus.InvalidCredentials);
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(3),
            signingCredentials: cred
        );
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return new AuthResult(AuthStatus.Ok, tokenString);
    }

    public async Task<AuthResult> UpdateRoleAsync(AuthDTO.UpdateRoleRequestDTO updateRoleRequest, int userId)
    {
        var user = await _authRepository.GetUserByIdAsync(userId);
        if (user is null)
            return new AuthResult(AuthStatus.UserNotFound);
        if (updateRoleRequest.Role != Roles.Admin && updateRoleRequest.Role != Roles.User)
            return new AuthResult(AuthStatus.InvalidRole);
        user.Role = updateRoleRequest.Role;
        await _authRepository.SaveChangesAsync();
        return new AuthResult(AuthStatus.Ok);
    }
}