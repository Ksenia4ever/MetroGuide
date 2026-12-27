using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface IFavoriteTourService
    {
        Task<List<FavoriteTourDto>> GetAllAsync(
            int accountId);

        Task<bool> AddAsync(
            int accountId, int tourId);

        Task<bool> RemoveAsync(
            int accountId, int tourId);
    }
}