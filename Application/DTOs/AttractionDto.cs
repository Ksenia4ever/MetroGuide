namespace MetroGuide.Application.DTOs
{
    public class AttractionDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string? TextGuide { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public List<AttractionMediaDto> Media { get; set; } = new();
    }
}