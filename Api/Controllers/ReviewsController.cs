using System.Security.Claims;
using MetroGuide.Application.DTOs.Reviews;
using MetroGuide.Application.Exceptions;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/tours/{tourId:int}/reviews")]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewService _reviewService;
        private readonly IAuthService _authService;

        public ReviewsController(
            IReviewService reviewService,
            IAuthService authService)
        {
            _reviewService = reviewService;
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetByTourId(int tourId)
        {
            var result =
                await _reviewService.GetByTourIdAsync(tourId);

            if (result == null)
            {
                return NotFound(new
                {
                    message = "Tour not found."
                });
            }

            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyReview(int tourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var review =
                await _reviewService.GetMyReviewAsync(
                    accountId.Value, tourId);

            if (review == null)
            {
                return NotFound(new
                {
                    message = "Review not found."
                });
            }

            return Ok(review);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            int tourId,
            [FromBody] ReviewRequest request)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            try
            {
                var review =
                    await _reviewService.CreateAsync(
                        accountId.Value, tourId, request);

                if (review == null)
                {
                    return NotFound(new
                    {
                        message = "Tour not found."
                    });
                }

                return CreatedAtAction(
                    nameof(GetMyReview),
                    new { tourId },
                    review);
            }
            catch (ReviewAlreadyExistsException ex)
            {
                return Conflict(new
                {
                    message = ex.Message
                });
            }
        }

        [HttpPut("me")]
        public async Task<IActionResult> Update(
            int tourId,
            [FromBody] ReviewRequest request)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var review =
                await _reviewService.UpdateAsync(
                    accountId.Value, tourId, request);

            if (review == null)
            {
                return NotFound(new
                {
                    message = "Review not found."
                });
            }

            return Ok(review);
        }

        [HttpDelete("me")]
        public async Task<IActionResult> Delete(int tourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var deleted =
                await _reviewService.DeleteAsync(
                    accountId.Value, tourId);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Review not found."
                });
            }

            return NoContent();
        }

        private async Task<int?> GetAccountIdAsync()
        {
            var identityUserId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(identityUserId))
            {
                return null;
            }

            var account =
                await _authService.GetCurrentUserAsync(
                    identityUserId);

            return account?.AccountId;
        }
    }
}