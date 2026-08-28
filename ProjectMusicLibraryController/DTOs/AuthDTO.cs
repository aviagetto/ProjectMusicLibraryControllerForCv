namespace ProjectMusicLibraryController.DTOs;

public class AuthDTO
{
    public record RegisterRequestDTO(string Username, string Password);
    public record LoginRequestDTO(string Username, string Password);
    public record AuthResponseDTO(string Token);
    public record UpdateRoleRequestDTO(string Role);
}