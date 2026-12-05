using ApiAggregation.Api.Models;
using System.Text.Json;

namespace ApiAggregation.Api.Clients
{
    public class WeatherClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WeatherClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<WeatherInfo> GetWeatherAsync(
            decimal latitude,
            decimal longitude,
            CancellationToken cancellationToken)
        {
            var apiKey = _configuration["ExternalApis:OpenWeather:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("The OpenWeather API key is missing.");
            }

            var path = FormattableString.Invariant(
                $"data/2.5/weather?lat={latitude}&lon={longitude}&units=metric");

            path += $"&appid={Uri.EscapeDataString(apiKey)}";

            using var response = await _httpClient.GetAsync(path, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(
                stream, cancellationToken: cancellationToken);

            var temperature = document.RootElement
                .GetProperty("main")
                .GetProperty("temp")
                .GetDecimal();

            return new WeatherInfo { TemperatureCelsius = temperature };
        }
    }
}
