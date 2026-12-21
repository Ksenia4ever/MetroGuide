using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/tour-themes")]
    public class TourThemesController : ControllerBase
    {
        private readonly ITourThemeService _tourThemeService;

        public TourThemesController(ITourThemeService tourThemeService)
        {
            _tourThemeService = tourThemeService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TourThemeDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var themes =
                await _tourThemeService.GetAllAsync(cancellationToken);

            return Ok(themes);
        }
    }
}