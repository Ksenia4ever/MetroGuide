using MetroGuide.Application.DTOs.Profile;
using MetroGuide.Application.Interfaces;

namespace MetroGuide.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _repository;

        public ProfileService(IProfileRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProfileDto?> GetAsync(int accountId)
        {
            return await _repository.GetAsync(accountId);
        }

        public async Task<ProfileDto?> UpdateAsync(
            int accountId,
            UpdateProfileRequest request)
        {
            var updated = await _repository.UpdateFullNameAsync(
                accountId,
                request.FullName.Trim());

            if (!updated)
            {
                return null;
            }

            return await _repository.GetAsync(accountId);
        }
    }
}