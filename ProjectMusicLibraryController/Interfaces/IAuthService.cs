using ProjectMusicLibraryController.DTOs;

namespace ProjectMusicLibraryController.Interfaces;

public interface IAuthService
{
     Task<AuthResult> RegisterUserAsync(AuthDTO.RegisterRequestDTO registerRequest);
     Task<AuthResult> LoginAsync(AuthDTO.LoginRequestDTO loginRequest);
     Task<AuthResult> UpdateRoleAsync(AuthDTO.UpdateRoleRequestDTO updateRoleRequest, int userId);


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