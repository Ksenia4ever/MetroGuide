using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IFavoriteTourRepository
    {
        Task<List<FavoriteTour>> GetByAccountIdAsync(
            int accountId);

        Task<bool> ExistsAsync(
            int accountId, int tourId);

        Task<bool> TourExistsAsync(int tourId);

        Task AddAsync(FavoriteTour favoriteTour);

        Task<bool> RemoveAsync(
            int accountId, int tourId);
    }
}