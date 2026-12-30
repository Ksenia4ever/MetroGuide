using MetroGuide.Application.DTOs.Profile;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Constants;
using MetroGuide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly MetroGuideDbContext _context;

        public ProfileRepository(MetroGuideDbContext context)
        {
            _context = context;
        }

        public async Task<ProfileDto?> GetAsync(int accountId)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.Id == accountId)
                .Select(a => new ProfileDto
                {
                    AccountId = a.Id,
                    FullName = a.FullName,
                    Email = a.Email,

                    FavoriteToursCount = _context.FavoriteTours
                        .Count(f => f.AccountId == a.Id),

                    ReviewsCount = _context.Reviews
                        .Count(r => r.AccountId == a.Id),

                    ActiveToursCount = _context.UserTours
                        .Count(ut =>
                            ut.AccountId == a.Id &&
                            ut.Status == UserTourStatuses.InProgress),

                    CompletedToursCount = _context.UserTours
                        .Count(ut =>
                            ut.AccountId == a.Id &&
                            ut.Status == UserTourStatuses.Completed)
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateFullNameAsync(
            int accountId,
            string fullName)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId);

            if (account == null)
            {
                return false;
            }

            account.FullName = fullName;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}