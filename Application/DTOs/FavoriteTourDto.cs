namespace MetroGuide.Application.DTOs
{
    public class FavoriteTourDto
    {
        public int TourId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }
    }
}