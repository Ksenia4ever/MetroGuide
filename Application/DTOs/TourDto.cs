namespace MetroGuide.Application.DTOs
{
    public class TourDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        public int StopsCount { get; set; }

        public List<TourThemeDto> Themes { get; set; } = new();
    }
}