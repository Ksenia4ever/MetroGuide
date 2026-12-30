using System.ComponentModel.DataAnnotations;

namespace MetroGuide.Application.DTOs.Profile
{
    public class UpdateProfileRequest
    {
        [Required]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;
    }
}