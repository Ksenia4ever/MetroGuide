using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class AttractionRepository : IAttractionRepository
    {
        private readonly MetroGuideDbContext _context;

        public AttractionRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<List<Attraction>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.Attractions
                .AsNoTracking()
                .Include(attraction => attraction.Media)
                .OrderBy(attraction => attraction.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<Attraction?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Attractions
                .AsNoTracking()
                .Include(attraction => attraction.Media)
                .FirstOrDefaultAsync(
                    attraction => attraction.Id == id,
                    cancellationToken);
        }

        public async Task<List<StationAttraction>> GetByStationIdAsync(
            int stationId,
            CancellationToken cancellationToken = default)
        {
            return await _context.StationAttractions
                .AsNoTracking()
                .Include(item => item.Attraction)
                    .ThenInclude(attraction => attraction.Media)
                .Where(item => item.MetroStationId == stationId)
                .OrderBy(item => item.DistanceMeters)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Attraction>> SearchAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            var pattern = "%" + name
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_") + "%";

            return await _context.Attractions
                .AsNoTracking()
                .Include(attraction => attraction.Media)
                .Where(attraction =>
                    EF.Functions.ILike(attraction.Name, pattern, "\\"))
                .OrderBy(attraction => attraction.Name)
                .ToListAsync(cancellationToken);
        }
    }
}