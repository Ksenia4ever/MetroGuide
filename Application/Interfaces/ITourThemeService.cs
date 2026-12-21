using MetroGuide.Application.DTOs;

namespace MetroGuide.Application.Interfaces
{
    public interface ITourThemeService
    {
        Task<List<TourThemeDto>> GetAllAsync(
            CancellationToken cancellationToken = default);
    }
}