using ApiAggregation.Api.Managers;
using ApiAggregation.Api.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ApiAggregation.Api.Controllers
{
    [ApiController]
    [Route("api/aggregation")]
    public class AggregationController : ControllerBase
    {
        private readonly AggregationManager _manager;

        public AggregationController(AggregationManager manager)
        {
            _manager = manager;
        }

        [HttpGet]
        public async Task<ActionResult<AggregationResponse>> Get(
        [FromQuery, Required, RegularExpression("^[A-Za-z]{2}$")] string countryCode,
        [FromQuery, Range(-90, 90)] decimal? latitude,
        [FromQuery, Range(-180, 180)] decimal? longitude,
        [FromQuery, StringLength(100)] string? searchTerm,
        CancellationToken cancellationToken)
        {
            if (latitude.HasValue != longitude.HasValue)
            {
                return BadRequest("Provide both latitude and longitude.");
            }

            var result = await _manager.GetAsync(
                 countryCode, latitude, longitude, searchTerm, cancellationToken);

            return Ok(result);
        }
    }
}
