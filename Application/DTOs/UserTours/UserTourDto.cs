namespace MetroGuide.Application.DTOs.UserTours
{
    public class UserTourDto
    {
        public int Id { get; set; }

        public int TourId { get; set; }

        public string TourTitle { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public int? CurrentTourStopId { get; set; }

        public int? CurrentStopNumber { get; set; }

        public int? NextTourStopId { get; set; }

        public int TotalStops { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}