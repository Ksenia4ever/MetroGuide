using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/stations")]
    public class StationsController : ControllerBase
    {
        private readonly IAttractionService _attractionService;

        public StationsController(IAttractionService attractionService)
        {
            _attractionService = attractionService;
        }

        [HttpGet("{stationId:int}/attractions")]
        public async Task<ActionResult<List<StationAttractionDto>>> GetAttractions(
            int stationId,
            CancellationToken cancellationToken)
        {
            var attractions =
                await _attractionService.GetByStationIdAsync(
                    stationId,
                    cancellationToken);

            return Ok(attractions);
        }
    }
}