using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class MetroLineRepository : IMetroLineRepository
    {
        private readonly MetroGuideDbContext _context;

        public MetroLineRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<List<MetroLine>> GetAllWithStationsAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.MetroLines
                .AsNoTracking()
                .Include(line => line.Stations)
                .OrderBy(line => line.DisplayOrder)
                .ToListAsync(cancellationToken);
        }
    }
}