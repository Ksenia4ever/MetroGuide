using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface ITourThemeRepository
    {
        Task<List<TourTheme>> GetAllAsync(
            CancellationToken cancellationToken = default);
    }
}