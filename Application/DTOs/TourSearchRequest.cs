namespace MetroGuide.Application.DTOs
{
    public class TourSearchRequest
    {
        public string? Title { get; set; }

        public int? ThemeId { get; set; }

        public int? AttractionId { get; set; }

        public int? StationId { get; set; }
    }
}