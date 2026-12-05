using ApiAggregation.Api.Models;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace ApiAggregation.Api.Clients
{
    public class WeatherClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public WeatherClient(HttpClient httpClient, IConfiguration configuration, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _cache = cache;
        }

        public async Task<WeatherInfo> GetWeatherAsync(decimal latitude, decimal longitude, CancellationToken cancellationToken)
        {
            var cacheKey = ("weather", latitude, longitude);

            if (_cache.TryGetValue<WeatherInfo>(cacheKey, out var cachedWeather) && cachedWeather is not null)
            {
                return cachedWeather;
            }


            var apiKey = _configuration["ExternalApis:OpenWeather:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("The OpenWeather API key is missing.");
            }

            var path = FormattableString.Invariant($"data/2.5/weather?lat={latitude}&lon={longitude}&units=metric");

            path += $"&appid={Uri.EscapeDataString(apiKey)}";

            using var response = await _httpClient.GetAsync(path, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var temperature = document.RootElement.GetProperty("main").GetProperty("temp").GetDecimal();

            var weather = new WeatherInfo { TemperatureCelsius = temperature };

            _cache.Set(cacheKey, weather, TimeSpan.FromMinutes(15));

            return weather;
        }
    }
}
