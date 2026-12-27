using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class FavoriteTourRepository : IFavoriteTourRepository
    {
        private readonly MetroGuideDbContext _context;

        public FavoriteTourRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<List<FavoriteTour>> GetByAccountIdAsync(
            int accountId)
        {
            return await _context.FavoriteTours
                .AsNoTracking()
                .Include(f => f.Tour)
                .Where(f => f.AccountId == accountId)
                .OrderBy(f => f.Tour.Title)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(
            int accountId, int tourId)
        {
            return await _context.FavoriteTours
                .AnyAsync(f =>
                    f.AccountId == accountId &&
                    f.TourId == tourId);
        }

        public async Task<bool> TourExistsAsync(int tourId)
        {
            return await _context.Tours
                .AnyAsync(t => t.Id == tourId);
        }

        public async Task AddAsync(FavoriteTour favoriteTour)
        {
            _context.FavoriteTours.Add(favoriteTour);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> RemoveAsync(
            int accountId, int tourId)
        {
            var favoriteTour = await _context.FavoriteTours
                .FirstOrDefaultAsync(f =>
                    f.AccountId == accountId &&
                    f.TourId == tourId);

            if (favoriteTour == null)
            {
                return false;
            }

            _context.FavoriteTours.Remove(favoriteTour);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}