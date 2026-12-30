using System.ComponentModel.DataAnnotations;

namespace MetroGuide.Application.DTOs.UserTours
{
    public class StartUserTourRequest
    {
        [Range(1, int.MaxValue)]
        public int TourId { get; set; }
    }
}