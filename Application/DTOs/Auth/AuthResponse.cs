namespace MetroGuide.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public int AccountId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}