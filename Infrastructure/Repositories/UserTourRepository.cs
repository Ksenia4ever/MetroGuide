using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Constants;
using MetroGuide.Domain.Entities;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace MetroGuide.Infrastructure.Repositories
{
    public class UserTourRepository : IUserTourRepository
    {
        private readonly MetroGuideDbContext _context;

        public UserTourRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<Tour?> GetTourWithStopsAsync(int tourId)
        {
            return await _context.Tours
                .AsNoTracking()
                .Include(t => t.TourStops)
                .FirstOrDefaultAsync(t => t.Id == tourId);
        }

        public async Task<List<UserTour>> GetByAccountIdAsync(
            int accountId)
        {
            return await GetUserToursQuery()
                .Where(x => x.AccountId == accountId)
                .OrderByDescending(x => x.StartedAt)
                .ToListAsync();
        }

        public async Task<UserTour?> GetByIdAsync(
            int accountId,
            int userTourId)
        {
            return await GetUserToursQuery()
                .FirstOrDefaultAsync(x =>
                    x.Id == userTourId &&
                    x.AccountId == accountId);
        }

        public async Task<UserTour?> GetActiveAsync(
            int accountId,
            int tourId)
        {
            return await GetUserToursQuery()
                .FirstOrDefaultAsync(x =>
                    x.AccountId == accountId &&
                    x.TourId == tourId &&
                    x.Status == UserTourStatuses.InProgress);
        }

        public async Task<bool> TryAddAsync(UserTour userTour)
        {
            _context.UserTours.Add(userTour);

            try
            {
                await _context.SaveChangesAsync();

                return true;
            }
            catch (DbUpdateException ex) when (
                ex.InnerException is PostgresException pgException &&
                pgException.SqlState == PostgresErrorCodes.UniqueViolation &&
                pgException.ConstraintName ==
                    "UX_UserTours_Active_AccountId_TourId")
            {
                _context.Entry(userTour).State =
                    EntityState.Detached;

                return false;
            }
        }

        public async Task<bool> TryUpdateProgressAsync(
            int accountId,
            int userTourId,
            int expectedCurrentTourStopId,
            int nextTourStopId)
        {
            var affectedRows = await _context.UserTours
                .Where(x =>
                    x.Id == userTourId &&
                    x.AccountId == accountId &&
                    x.Status == UserTourStatuses.InProgress &&
                    x.CurrentTourStopId == expectedCurrentTourStopId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.CurrentTourStopId,
                        (int?)nextTourStopId));

            return affectedRows == 1;
        }

        public async Task<bool> TryCompleteAsync(
            int accountId,
            int userTourId,
            int expectedCurrentTourStopId,
            DateTime completedAt)
        {
            var affectedRows = await _context.UserTours
                .Where(x =>
                    x.Id == userTourId &&
                    x.AccountId == accountId &&
                    x.Status == UserTourStatuses.InProgress &&
                    x.CurrentTourStopId == expectedCurrentTourStopId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        x => x.Status,
                        UserTourStatuses.Completed)
                    .SetProperty(
                        x => x.CompletedAt,
                        (DateTime?)completedAt));

            return affectedRows == 1;
        }

        private IQueryable<UserTour> GetUserToursQuery()
        {
            return _context.UserTours
                .AsNoTracking()
                .Include(x => x.Tour)
                .ThenInclude(t => t.TourStops);
        }
    }
}