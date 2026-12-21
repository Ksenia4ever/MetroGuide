using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MetroGuide.Api.Controllers
{
    [ApiController]
    [Route("api/metro-lines")]
    public class MetroLinesController : ControllerBase
    {
        private readonly IMetroLineService _metroLineService;

        public MetroLinesController(IMetroLineService metroLineService)
        {
            _metroLineService = metroLineService;
        }

        [HttpGet]
        public async Task<ActionResult<List<MetroLineDto>>> GetAll(
            CancellationToken cancellationToken)
        {
            var metroLines =
                await _metroLineService.GetAllAsync(cancellationToken);

            return Ok(metroLines);
        }
    }
}