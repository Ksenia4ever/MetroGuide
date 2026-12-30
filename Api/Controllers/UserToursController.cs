using System.Security.Claims;
using MetroGuide.Application.DTOs.UserTours;
using MetroGuide.Application.Exceptions;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/user-tours")]
    public class UserToursController : ControllerBase
    {
        private readonly IUserTourService _userTourService;
        private readonly IAuthService _authService;

        public UserToursController(
            IUserTourService userTourService,
            IAuthService authService)
        {
            _userTourService = userTourService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var userTours =
                await _userTourService.GetByAccountIdAsync(
                    accountId.Value);

            return Ok(userTours);
        }

        [HttpGet("{userTourId:int}")]
        public async Task<IActionResult> GetById(int userTourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var userTour = await _userTourService.GetByIdAsync(
                accountId.Value, userTourId);

            if (userTour == null)
            {
                return NotFound(new
                {
                    message = "User tour not found."
                });
            }

            return Ok(userTour);
        }

        [HttpPost("start")]
        public async Task<IActionResult> Start(
            [FromBody] StartUserTourRequest request)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            try
            {
                var userTour = await _userTourService.StartAsync(
                    accountId.Value, request);

                if (userTour == null)
                {
                    return NotFound(new
                    {
                        message = "Tour not found."
                    });
                }

                return Ok(userTour);
            }
            catch (UserTourStateException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{userTourId:int}/progress")]
        public async Task<IActionResult> UpdateProgress(
            int userTourId,
            [FromBody] UpdateUserTourProgressRequest request)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            try
            {
                var userTour =
                    await _userTourService.UpdateProgressAsync(
                        accountId.Value,
                        userTourId,
                        request);

                if (userTour == null)
                {
                    return NotFound(new
                    {
                        message = "User tour not found."
                    });
                }

                return Ok(userTour);
            }
            catch (UserTourStateException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpPut("{userTourId:int}/complete")]
        public async Task<IActionResult> Complete(int userTourId)
        {
            var accountId = await GetAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            try
            {
                var userTour =
                    await _userTourService.CompleteAsync(
                        accountId.Value, userTourId);

                if (userTour == null)
                {
                    return NotFound(new
                    {
                        message = "User tour not found."
                    });
                }

                return Ok(userTour);
            }
            catch (UserTourStateException ex)
            {
                return Conflict(new { message = ex.Message });
            }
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