namespace MetroGuide.Application.DTOs
{
    public class MetroLineDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public List<MetroStationDto> Stations { get; set; } = new();
    }
}