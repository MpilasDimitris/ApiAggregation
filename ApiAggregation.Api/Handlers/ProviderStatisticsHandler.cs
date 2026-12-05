using ApiAggregation.Api.Repositories;
using System.Diagnostics;

namespace ApiAggregation.Api.Handlers
{
    public class ProviderStatisticsHandler : DelegatingHandler
    {
        private readonly string _provider;
        private readonly RequestStatisticsRepository _repository;

        public ProviderStatisticsHandler(
            string provider,
            RequestStatisticsRepository repository)
        {
            _provider = provider;
            _repository = repository;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            finally
            {
                stopwatch.Stop();
                _repository.Record(_provider, stopwatch.Elapsed);
            }
        }
    }
}