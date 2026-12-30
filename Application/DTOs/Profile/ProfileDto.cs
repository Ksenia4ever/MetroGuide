namespace MetroGuide.Application.DTOs.Profile
{
    public class ProfileDto
    {
        public int AccountId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int FavoriteToursCount { get; set; }

        public int ReviewsCount { get; set; }

        public int ActiveToursCount { get; set; }

        public int CompletedToursCount { get; set; }
    }
}