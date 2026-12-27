namespace MetroGuide.Application.DTOs.Reviews
{
    public class TourReviewsDto
    {
        public int TourId { get; set; }

        public double? AverageRating { get; set; }

        public int ReviewCount { get; set; }

        public List<ReviewDto> Reviews { get; set; } = new();
    }
}