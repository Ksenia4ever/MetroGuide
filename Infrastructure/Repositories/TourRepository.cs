using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class TourRepository : ITourRepository
    {
        private readonly MetroGuideDbContext _context;

        public TourRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<List<Tour>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Tours
                .AsNoTracking()
                .Include(tour => tour.TourStops)
                .Include(tour => tour.TourThemeLinks)
                    .ThenInclude(link => link.TourTheme)
                .OrderBy(tour => tour.Title)
                .ToListAsync(cancellationToken);
        }

        public async Task<Tour?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Tours
                .AsNoTracking()
                .Include(tour => tour.TourStops)
                    .ThenInclude(stop => stop.MetroStation)
                .Include(tour => tour.TourStops)
                    .ThenInclude(stop => stop.TourStopAttractions)
                        .ThenInclude(link => link.Attraction)
                .Include(tour => tour.TourThemeLinks)
                    .ThenInclude(link => link.TourTheme)
                .FirstOrDefaultAsync(
                    tour => tour.Id == id,
                    cancellationToken);
        }

        public async Task<List<Tour>> SearchAsync(
            string? title,
            int? themeId,
            int? attractionId,
            int? stationId,
            CancellationToken cancellationToken = default)
        {
            var query = _context.Tours
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(title))
            {
                var normalizedTitle = title.Trim().ToLower();

                query = query.Where(tour =>
                    tour.Title.ToLower().Contains(normalizedTitle));
            }

            if (themeId.HasValue)
            {
                query = query.Where(tour =>
                    tour.TourThemeLinks.Any(link =>
                        link.TourThemeId == themeId.Value));
            }

            if (attractionId.HasValue)
            {
                query = query.Where(tour =>
                    tour.TourStops.Any(stop =>
                        stop.TourStopAttractions.Any(link =>
                            link.AttractionId == attractionId.Value)));
            }

            if (stationId.HasValue)
            {
                query = query.Where(tour =>
                    tour.TourStops.Any(stop =>
                        stop.MetroStationId == stationId.Value));
            }

            return await query
                .Include(tour => tour.TourStops)
                .Include(tour => tour.TourThemeLinks)
                    .ThenInclude(link => link.TourTheme)
                .OrderBy(tour => tour.Title)
                .ToListAsync(cancellationToken);
        }
    }
}