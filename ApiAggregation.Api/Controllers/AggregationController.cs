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
            CancellationToken cancellationToken)
        {
            var result = await _manager.GetAsync(countryCode, cancellationToken);
            return Ok(result);
        }
    }
}
