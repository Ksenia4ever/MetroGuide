using System.ComponentModel.DataAnnotations;

namespace MetroGuide.Application.DTOs.UserTours
{
    public class UpdateUserTourProgressRequest
    {
        [Range(1, int.MaxValue)]
        public int TourStopId { get; set; }
    }
}