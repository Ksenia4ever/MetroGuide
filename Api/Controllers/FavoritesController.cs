using System.Security.Claims;
using MetroGuide.Application.Interfaces;
using MetroGuide.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/favorites")]
    [Authorize]
    public class FavoritesController : ControllerBase
    {
        private readonly IFavoriteTourService _service;
        private readonly MetroGuideDbContext _context;

        public FavoritesController(
            IFavoriteTourService service,
            MetroGuideDbContext context)
        {
            _service = service;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var favorites = await _service.GetAllAsync(
                accountId.Value);

            return Ok(favorites);
        }

        [HttpPost("{tourId:int}")]
        public async Task<IActionResult> Add(int tourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var result = await _service.AddAsync(
                accountId.Value, tourId);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Tour not found."
                });
            }

            return NoContent();
        }

        [HttpDelete("{tourId:int}")]
        public async Task<IActionResult> Remove(int tourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var result = await _service.RemoveAsync(
                accountId.Value, tourId);

            if (!result)
            {
                return NotFound(new
                {
                    message = "Favorite tour not found."
                });
            }

            return NoContent();
        }

        private async Task<int?> GetAccountIdAsync()
        {
            var identityUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (identityUserId == null)
            {
                return null;
            }

            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.IdentityUserId == identityUserId)
                .Select(a => (int?)a.Id)
                .FirstOrDefaultAsync();
        }
    }
}