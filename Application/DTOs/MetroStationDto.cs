namespace MetroGuide.Application.DTOs
{
    public class MetroStationDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public double MapX { get; set; }

        public double MapY { get; set; }
    }
}