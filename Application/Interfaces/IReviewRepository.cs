using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IReviewRepository
    {
        Task<bool> TourExistsAsync(int tourId);

        Task<List<Review>> GetByTourIdAsync(int tourId);

        Task<Review?> GetByAccountAndTourAsync(
            int accountId,
            int tourId);

        Task<bool> TryAddAsync(Review review);

        void Remove(Review review);

        Task SaveChangesAsync();
    }
}