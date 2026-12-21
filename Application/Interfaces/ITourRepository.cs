using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface ITourRepository
    {
        Task<List<Tour>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<Tour?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<Tour>> SearchAsync(
            string? title,
            int? themeId,
            int? attractionId,
            int? stationId,
            CancellationToken cancellationToken = default);
    }
}