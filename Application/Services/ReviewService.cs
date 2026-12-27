using MetroGuide.Application.DTOs.Reviews;
using MetroGuide.Application.Exceptions;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _repository;

        public ReviewService(IReviewRepository repository)
        {
            _repository = repository;
        }

        public async Task<TourReviewsDto?> GetByTourIdAsync(
            int tourId)
        {
            if (!await _repository.TourExistsAsync(tourId))
            {
                return null;
            }

            var reviews =
                await _repository.GetByTourIdAsync(tourId);

            return new TourReviewsDto
            {
                TourId = tourId,

                AverageRating = reviews.Count == 0
                    ? null
                    : Math.Round(
                        reviews.Average(r => r.Rating), 2),

                ReviewCount = reviews.Count,

                Reviews = reviews
                    .Select(MapToDto)
                    .ToList()
            };
        }

        public async Task<ReviewDto?> GetMyReviewAsync(
            int accountId,
            int tourId)
        {
            var review =
                await _repository.GetByAccountAndTourAsync(
                    accountId, tourId);

            return review == null
                ? null
                : MapToDto(review);
        }

        public async Task<ReviewDto?> CreateAsync(
            int accountId,
            int tourId,
            ReviewRequest request)
        {
            if (!await _repository.TourExistsAsync(tourId))
            {
                return null;
            }

            var existingReview =
                await _repository.GetByAccountAndTourAsync(
                    accountId, tourId);

            if (existingReview != null)
            {
                throw new ReviewAlreadyExistsException();
            }

            var review = new Review
            {
                AccountId = accountId,
                TourId = tourId,
                Rating = request.Rating,
                Comment = NormalizeComment(request.Comment),
                CreatedAt = DateTime.UtcNow
            };

            var added = await _repository.TryAddAsync(review);

            if (!added)
            {
                throw new ReviewAlreadyExistsException();
            }

            return await GetMyReviewAsync(accountId, tourId);
        }

        public async Task<ReviewDto?> UpdateAsync(
            int accountId,
            int tourId,
            ReviewRequest request)
        {
            var review =
                await _repository.GetByAccountAndTourAsync(
                    accountId, tourId);

            if (review == null)
            {
                return null;
            }

            review.Rating = request.Rating;
            review.Comment = NormalizeComment(request.Comment);

            await _repository.SaveChangesAsync();

            return MapToDto(review);
        }

        public async Task<bool> DeleteAsync(
            int accountId,
            int tourId)
        {
            var review =
                await _repository.GetByAccountAndTourAsync(
                    accountId, tourId);

            if (review == null)
            {
                return false;
            }

            _repository.Remove(review);

            await _repository.SaveChangesAsync();

            return true;
        }

        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                TourId = review.TourId,
                AuthorName = review.Account.FullName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }

        private static string? NormalizeComment(string? comment)
        {
            return string.IsNullOrWhiteSpace(comment)
                ? null
                : comment.Trim();
        }
    }
}