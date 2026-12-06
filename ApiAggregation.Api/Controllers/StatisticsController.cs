using ApiAggregation.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ApiAggregation.Api.Controllers
{
    [ApiController]
    [Route("api/statistics")]
    [Authorize]
    public class StatisticsController : ControllerBase
    {
        private readonly RequestStatisticsRepository _repository;

        public StatisticsController(RequestStatisticsRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var providers = _repository.GetAll()
                .GroupBy(row => row.Provider)
                .OrderBy(group => group.Key)
                .Select(group => new
                {
                    Provider = group.Key,
                    TotalRequests = group.Sum(row => row.RequestCount),
                    AverageMilliseconds = group.Sum(row => row.TotalMilliseconds)
                        / group.Sum(row => row.RequestCount),
                    Buckets = group.Select(row => new
                    {
                        row.Bucket,
                        row.RequestCount,
                        row.AverageMilliseconds
                    }).ToList()
                })
                .ToList();

            return Ok(providers);
        }
    }
}
