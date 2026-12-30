using MetroGuide.Application.DTOs.Profile;

namespace MetroGuide.Application.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileDto?> GetAsync(int accountId);

        Task<ProfileDto?> UpdateAsync(
            int accountId,
            UpdateProfileRequest request);
    }
}