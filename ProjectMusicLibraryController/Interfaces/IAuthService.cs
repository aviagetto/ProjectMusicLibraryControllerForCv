using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IAuthService
{
     Task<AuthResult> RegisterUserAsync(AuthDto.RegisterRequestDTO registerRequest);
     Task<AuthResult> LoginAsync(AuthDto.LoginRequestDTO loginRequest);
     Task<AuthResult> UpdateRoleAsync(AuthDto.UpdateRoleRequestDTO updateRoleRequest, int userId);


}
public record AuthResult(AuthStatus Status, string? Token = null);

public enum AuthStatus
{
     Ok,
     UsernameTaken,
     InvalidCredentials,
     UserNotFound,
     InvalidRole
}