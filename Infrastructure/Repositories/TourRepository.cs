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
                .Include(tour => tour.TourThemeLinks)
                    .ThenInclude(link => link.TourTheme)
                .FirstOrDefaultAsync(
                    tour => tour.Id == id,
                    cancellationToken);
        }
    }
}