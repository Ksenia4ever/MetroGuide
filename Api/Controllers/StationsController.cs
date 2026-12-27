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
        private readonly IMetroLineService _metroLineService;

        public StationsController(
            IAttractionService attractionService,
            IMetroLineService metroLineService)
        {
            _attractionService = attractionService;
            _metroLineService = metroLineService;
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

        [HttpGet("search")]
        public async Task<ActionResult<List<MetroStationDto>>> Search(
            [FromQuery] string? name,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest("Search name is required.");
            }

            var stations =
                await _metroLineService.SearchStationsAsync(
                    name,
                    cancellationToken);

            return Ok(stations);
        }
    }
}