using ApiAggregation.Api.Models;
using System.Collections.Concurrent;

namespace ApiAggregation.Api.Repositories
{
    public class RequestStatisticsRepository
    {
        private readonly ConcurrentDictionary<
            (string Provider, string Bucket), RequestBucketStatistics> _statistics = new();

        public void Record(string provider, TimeSpan duration)
        {
            var milliseconds = duration.TotalMilliseconds;

            var bucket = milliseconds switch
            {
                < 100 => "fast",
                <= 200 => "average",
                _ => "slow"
            };

            var key = (provider, bucket);

            _statistics.AddOrUpdate(key,
                new RequestBucketStatistics(provider, bucket, 1, milliseconds),
                (_, previous) => previous with
                {
                    RequestCount = previous.RequestCount + 1,
                    TotalMilliseconds = previous.TotalMilliseconds + milliseconds
                });
        }

        public IReadOnlyList<RequestBucketStatistics> GetAll()
        {
            return _statistics.ToArray().Select(entry => entry.Value).ToList();
        }
    }
}
