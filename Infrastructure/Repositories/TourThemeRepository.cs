using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class TourThemeRepository : ITourThemeRepository
    {
        private readonly MetroGuideDbContext _context;

        public TourThemeRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<List<TourTheme>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.TourThemes
                .AsNoTracking()
                .OrderBy(theme => theme.Name)
                .ToListAsync(cancellationToken);
        }
    }
}