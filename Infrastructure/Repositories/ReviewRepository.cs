using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MetroGuide.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MetroGuideDbContext _context;

        public ReviewRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<bool> TourExistsAsync(int tourId)
        {
            return await _context.Tours
                .AnyAsync(t => t.Id == tourId);
        }

        public async Task<List<Review>> GetByTourIdAsync(int tourId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.Account)
                .Where(r => r.TourId == tourId)
                .OrderByDescending(r => r.CreatedAt)
                .ThenByDescending(r => r.Id)
                .ToListAsync();
        }

        public async Task<Review?> GetByAccountAndTourAsync(
            int accountId,
            int tourId)
        {
            return await _context.Reviews
                .Include(r => r.Account)
                .FirstOrDefaultAsync(r =>
                    r.AccountId == accountId &&
                    r.TourId == tourId);
        }

        public async Task<bool> TryAddAsync(Review review)
        {
            _context.Reviews.Add(review);

            try
            {
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException pgException &&
                pgException.SqlState == PostgresErrorCodes.UniqueViolation &&
                pgException.ConstraintName == "IX_Reviews_AccountId_TourId")
            {
                _context.Entry(review).State =
                    EntityState.Detached;

                return false;
            }
        }

        public void Remove(Review review)
        {
            _context.Reviews.Remove(review);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}