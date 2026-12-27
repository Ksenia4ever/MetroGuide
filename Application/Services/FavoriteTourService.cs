using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class FavoriteTourService : IFavoriteTourService
    {
        private readonly IFavoriteTourRepository _repository;

        public FavoriteTourService(
            IFavoriteTourRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<FavoriteTourDto>> GetAllAsync(
            int accountId)
        {
            var favoriteTours =
                await _repository.GetByAccountIdAsync(accountId);

            return favoriteTours.Select(f => new FavoriteTourDto
            {
                TourId = f.TourId,
                Title = f.Tour.Title,
                Description = f.Tour.Description,
                DurationMinutes = f.Tour.DurationMinutes
            }).ToList();
        }

        public async Task<bool> AddAsync(
            int accountId, int tourId)
        {
            if (!await _repository.TourExistsAsync(tourId))
            {
                return false;
            }

            if (await _repository.ExistsAsync(accountId, tourId))
            {
                return true;
            }

            var favoriteTour = new FavoriteTour
            {
                AccountId = accountId,
                TourId = tourId
            };

            await _repository.AddAsync(favoriteTour);

            return true;
        }

        public async Task<bool> RemoveAsync(
            int accountId, int tourId)
        {
            return await _repository.RemoveAsync(
                accountId, tourId);
        }
    }
}