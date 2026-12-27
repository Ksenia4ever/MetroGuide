using MetroGuide.Application.DTOs.Reviews;

namespace MetroGuide.Application.Interfaces
{
    public interface IReviewService
    {
        Task<TourReviewsDto?> GetByTourIdAsync(
            int tourId);

        Task<ReviewDto?> GetMyReviewAsync(
            int accountId,
            int tourId);

        Task<ReviewDto?> CreateAsync(
            int accountId,
            int tourId,
            ReviewRequest request);

        Task<ReviewDto?> UpdateAsync(
            int accountId,
            int tourId,
            ReviewRequest request);

        Task<bool> DeleteAsync(
            int accountId,
            int tourId);
    }
}