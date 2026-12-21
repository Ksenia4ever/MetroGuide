namespace MetroGuide.Application.DTOs
{
    public class TourStopDto
    {
        public int Id { get; set; }

        public int StopOrder { get; set; }

        public string? GuideComment { get; set; }

        public int MetroStationId { get; set; }

        public string MetroStationName { get; set; } = string.Empty;

        public List<TourStopAttractionDto> Attractions { get; set; } = new();
    }
}