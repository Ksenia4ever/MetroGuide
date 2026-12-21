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
    }
}