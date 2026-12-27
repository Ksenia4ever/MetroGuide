using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/attractions")]
    public class AttractionsController : ControllerBase
    {
        private readonly IAttractionService _attractionService;

        public AttractionsController(
            IAttractionService attractionService)
        {
            _attractionService = attractionService;
        }

        [HttpGet]
        public async Task<ActionResult<List<AttractionDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var attractions =
                await _attractionService.GetAllAsync(
                    cancellationToken);

            return Ok(attractions);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AttractionDto>> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var attraction =
                await _attractionService.GetByIdAsync(
                    id,
                    cancellationToken);

            if (attraction is null)
            {
                return NotFound();
            }

            return Ok(attraction);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<AttractionDto>>> Search(
            [FromQuery] string? name,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Search name is required.");
            }

            var attractions =
                await _attractionService.SearchAsync(
                    name,
                    cancellationToken);

            return Ok(attractions);
        }
    }
}