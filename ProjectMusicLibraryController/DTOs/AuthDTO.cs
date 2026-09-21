using System.ComponentModel.DataAnnotations;

namespace ProjectMusicLibraryController.DTOs;

public class AuthDTO
{
    public class RegisterRequestDTO
    {
        [Required, MinLength(5)]
        public string Username { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }    public record LoginRequestDTO(string Username, string Password);
    public record AuthResponseDTO(string Token);
    public record UpdateRoleRequestDTO(string Role);
}