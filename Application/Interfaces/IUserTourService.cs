using MetroGuide.Application.DTOs.UserTours;

namespace MetroGuide.Application.Interfaces
{
    public interface IUserTourService
    {
        Task<List<UserTourDto>> GetByAccountIdAsync(
            int accountId);

        Task<UserTourDto?> GetByIdAsync(
            int accountId,
            int userTourId);

        Task<UserTourDto?> StartAsync(
            int accountId,
            StartUserTourRequest request);

        Task<UserTourDto?> UpdateProgressAsync(
            int accountId,
            int userTourId,
            UpdateUserTourProgressRequest request);

        Task<UserTourDto?> CompleteAsync(
            int accountId,
            int userTourId);
    }
}