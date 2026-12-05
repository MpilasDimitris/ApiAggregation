using ApiAggregation.Api.Clients;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ApiAggregation.Tests
{
    public class WeatherClientTests
    {
        [Fact]
        public async Task GetWeatherAsync_RequestsMetricUnitsAndMapsTemperature()
        {

            // Arrange
            var handler = new WeatherResponseHandler();
            using var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example.test/")
            };

            var settings = new Dictionary<string, string?>
            {
                ["ExternalApis:OpenWeather:ApiKey"] = "test-key"
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var client = new WeatherClient(httpClient, configuration, cache);

            // Act
            var weather = await client.GetWeatherAsync(37.98m, 23.72m, CancellationToken.None);
            Assert.Equal(1, handler.CallCount);

            // Assert
            Assert.Contains("lat=37.98", handler.Query);
            Assert.Contains("lon=23.72", handler.Query);
            Assert.Contains("units=metric", handler.Query);
            Assert.Equal(18.5m, weather.TemperatureCelsius);
            var cachedWeather = await client.GetWeatherAsync(37.98m, 23.72m, CancellationToken.None);

            Assert.Equal(18.5m, cachedWeather.TemperatureCelsius);
            Assert.Equal(1, handler.CallCount);

            // Different longitude: fetch weather for the new location.
            await client.GetWeatherAsync(37.98m, 24.00m, CancellationToken.None);
            Assert.Equal(2, handler.CallCount);
        }

        private class WeatherResponseHandler : HttpMessageHandler
        {
            public string Query { get; private set; } = string.Empty;
            public int CallCount { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                CallCount++;
                Query = request.RequestUri!.Query;

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        """{"main":{"temp":18.5,"feels_like":17.2}}""",
                        Encoding.UTF8,
                        "application/json")
                };

                return Task.FromResult(response);
            }
        }
    }
}
