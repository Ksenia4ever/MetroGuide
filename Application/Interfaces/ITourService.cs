using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface ITourService
    {
        Task<List<TourDto>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<TourDetailsDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<TourDto>> SearchAsync(
            TourSearchRequest request,
            CancellationToken cancellationToken = default);
    }
}