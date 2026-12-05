using ApiAggregation.Api.Clients;
using ApiAggregation.Api.Models;

namespace ApiAggregation.Api.Managers
{
    public class AggregationManager
    {
        private readonly CountryClient _countryClient;
        private readonly WeatherClient _weatherClient;

        public AggregationManager(
            CountryClient countryClient,
            WeatherClient weatherClient)
        {
            _countryClient = countryClient;
            _weatherClient = weatherClient;
        }

        public async Task<AggregationResponse> GetAsync(
            string countryCode,
            decimal? latitude,
            decimal? longitude,
            CancellationToken cancellationToken)
        {
            var countryTask = _countryClient.GetCountryAsync(
                countryCode.ToUpperInvariant(), cancellationToken);

            if (latitude.HasValue && longitude.HasValue)
            {
                var weatherTask = _weatherClient.GetWeatherAsync(
                    latitude.Value, longitude.Value, cancellationToken);

                await Task.WhenAll(countryTask, weatherTask);

                return new AggregationResponse
                {
                    Country = await countryTask,
                    Weather = await weatherTask
                };
            }

            return new AggregationResponse
            {
                Country = await countryTask
            };
        }
    }
}
