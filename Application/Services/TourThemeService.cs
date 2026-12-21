using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;

namespace MetroGuide.Application.Services
{
    public class TourThemeService : ITourThemeService
    {
        private readonly ITourThemeRepository _tourThemeRepository;

        public TourThemeService(ITourThemeRepository tourThemeRepository)
        {
            _tourThemeRepository = tourThemeRepository;
        }

        public async Task<List<TourThemeDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var themes =
                await _tourThemeRepository.GetAllAsync(cancellationToken);

            return themes
                .Select(theme => new TourThemeDto
                {
                    Id = theme.Id,
                    Name = theme.Name
                })
                .ToList();
        }
    }
}