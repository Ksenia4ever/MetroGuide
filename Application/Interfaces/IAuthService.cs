using MetroGuide.Application.DTOs.Auth;

namespace MetroGuide.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);

        Task<AuthResponse?> LoginAsync(LoginRequest request);

        Task LogoutAsync();

        Task<AuthResponse?> GetCurrentUserAsync(string identityUserId);
    }
}