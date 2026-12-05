using ApiAggregation.Api.Clients;
using ApiAggregation.Api.Models;

namespace ApiAggregation.Api.Managers
{
    public class AggregationManager
    {
        private readonly CountryClient _countryClient;
        private readonly WeatherClient _weatherClient;
        private readonly ILogger<AggregationManager> _logger;

        public AggregationManager(
            CountryClient countryClient,
            WeatherClient weatherClient,
            ILogger<AggregationManager> logger)
        {
            _countryClient = countryClient;
            _weatherClient = weatherClient;
            _logger = logger;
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
                var weatherTask = TryGetWeatherAsync(
                    latitude.Value, longitude.Value, cancellationToken);

                await Task.WhenAll(countryTask, weatherTask);

                var result = new AggregationResponse
                {
                    Country = await countryTask,
                    Weather = await weatherTask
                };

                if (result.Weather is null)
                {
                    result.Warnings.Add("Weather data is currently unavailable.");
                }

                return result;
            }

            return new AggregationResponse
            {
                Country = await countryTask
            };
        }

        private async Task<WeatherInfo?> TryGetWeatherAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken)
        {
            try
            {
                return await _weatherClient.GetWeatherAsync(
                    latitude, longitude, cancellationToken);
            }
            catch (HttpRequestException ex) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "OpenWeather request failed. HTTP status: {StatusCode}",
                    (int?)ex.StatusCode);

                return null;
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("OpenWeather request timed out.");
                return null;
            }
        }
    }
}
