using MetroGuide.Application.DTOs.Profile;

namespace MetroGuide.Application.Interfaces
{
    public interface IProfileRepository
    {
        Task<ProfileDto?> GetAsync(int accountId);

        Task<bool> UpdateFullNameAsync(
            int accountId,
            string fullName);
    }
}