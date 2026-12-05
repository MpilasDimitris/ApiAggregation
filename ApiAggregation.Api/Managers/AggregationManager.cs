using ApiAggregation.Api.Clients;
using ApiAggregation.Api.Models;
using System.Text.Json;

namespace ApiAggregation.Api.Managers
{
    public class AggregationManager
    {
        private readonly CountryClient _countryClient;
        private readonly WeatherClient _weatherClient;
        private readonly ILogger<AggregationManager> _logger;
        private readonly NewsClient _newsClient;

        public AggregationManager(
            CountryClient countryClient,
            WeatherClient weatherClient,
            ILogger<AggregationManager> logger,
            NewsClient newsClient)
        {
            _countryClient = countryClient;
            _weatherClient = weatherClient;
            _logger = logger;
            _newsClient = newsClient;
        }

        public async Task<AggregationResponse> GetAsync(string countryCode, decimal? latitude, decimal? longitude, string? searchTerm, DateTimeOffset? publishedFrom, string newsOrder, CancellationToken cancellationToken)
        {
            var includeWeather = latitude.HasValue && longitude.HasValue;
            var includeNews = !string.IsNullOrWhiteSpace(searchTerm);

            var countryTask = _countryClient.GetCountryAsync(
                countryCode.ToUpperInvariant(), cancellationToken);

            var weatherTask = latitude is decimal lat && longitude is decimal lon
                ? TryGetWeatherAsync(lat, lon, cancellationToken)
                : Task.FromResult<WeatherInfo?>(null);

            var newsTask = includeNews
                ? TryGetNewsAsync(searchTerm!.Trim(), cancellationToken)
                : Task.FromResult<List<NewsArticle>?>(null);

            await Task.WhenAll(countryTask, weatherTask, newsTask);

            var result = new AggregationResponse
            {
                Country = await countryTask,
                Weather = await weatherTask,
                News = await newsTask
            };

            if (result.News is not null)
            {
                result.News = NewsArticleQuery.Apply(result.News, publishedFrom, newsOrder);
            }

            if (includeWeather && result.Weather is null)
            {
                result.Warnings.Add("Weather data is currently unavailable.");
            }

            if (includeNews && result.News is null)
            {
                result.Warnings.Add("News data is currently unavailable.");
            }

            return result;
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

        private async Task<List<NewsArticle>?> TryGetNewsAsync(string searchTerm, CancellationToken cancellationToken)
        {
            try
            {
                return await _newsClient.SearchAsync(searchTerm, cancellationToken);
            }
            catch (HttpRequestException ex) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("NewsAPI request failed. HTTP status: {StatusCode}",
                    (int?)ex.StatusCode);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("NewsAPI request timed out.");
            }
            catch (JsonException)
            {
                _logger.LogWarning("NewsAPI returned an unreadable article response.");
            }

            return null;
        }
    }
}
