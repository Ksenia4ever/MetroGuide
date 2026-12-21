using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/tours")]
    public class ToursController : ControllerBase
    {
        private readonly ITourService _tourService;

        public ToursController(ITourService tourService)
        {
            _tourService = tourService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TourDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var tours =
                await _tourService.GetAllAsync(cancellationToken);

            return Ok(tours);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TourDetailsDto>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var tour =
                await _tourService.GetByIdAsync(
                    id,
                    cancellationToken);

            if (tour is null)
            {
                return NotFound();
            }

            return Ok(tour);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<TourDto>>> Search(
            [FromQuery] TourSearchRequest request,
            CancellationToken cancellationToken)
        {
            var tours =
                await _tourService.SearchAsync(
                    request,
                    cancellationToken);

            return Ok(tours);
        }
    }
}