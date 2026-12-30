using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IUserTourRepository
    {
        Task<Tour?> GetTourWithStopsAsync(int tourId);

        Task<List<UserTour>> GetByAccountIdAsync(
            int accountId);

        Task<UserTour?> GetByIdAsync(
            int accountId,
            int userTourId);

        Task<UserTour?> GetActiveAsync(
            int accountId,
            int tourId);

        Task<bool> TryAddAsync(UserTour userTour);

        Task<bool> TryUpdateProgressAsync(
            int accountId,
            int userTourId,
            int expectedCurrentTourStopId,
            int nextTourStopId);

        Task<bool> TryCompleteAsync(
            int accountId,
            int userTourId,
            int expectedCurrentTourStopId,
            DateTime completedAt);
    }
}