using System.Security.Claims;
using MetroGuide.Application.DTOs.Profile;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/profile")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;
        private readonly IAuthService _authService;

        public ProfileController(
            IProfileService profileService,
            IAuthService authService)
        {
            _profileService = profileService;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var accountId = await GetCurrentAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var profile = await _profileService
                .GetAsync(accountId.Value);

            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Profile not found."
                });
            }

            return Ok(profile);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile(
            UpdateProfileRequest request)
        {
            var accountId = await GetCurrentAccountIdAsync();

            if (accountId == null)
            {
                return Unauthorized();
            }

            var profile = await _profileService.UpdateAsync(
                accountId.Value,
                request);

            if (profile == null)
            {
                return NotFound(new
                {
                    message = "Profile not found."
                });
            }

            return Ok(profile);
        }

        private async Task<int?> GetCurrentAccountIdAsync()
        {
            var identityUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(identityUserId))
            {
                return null;
            }

            var account = await _authService
                .GetCurrentUserAsync(identityUserId);

            return account?.AccountId;
        }
    }
}