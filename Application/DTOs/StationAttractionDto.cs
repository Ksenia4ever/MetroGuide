namespace MetroGuide.Application.DTOs
{
    public class StationAttractionDto
    {
        public int AttractionId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DistanceMeters { get; set; }

        public int? WalkingMinutes { get; set; }

        public string? PreviewUrl { get; set; }
    }
}