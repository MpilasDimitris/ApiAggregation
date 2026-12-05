using ApiAggregation.Api.Clients;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ApiAggregation.Tests
{
    public class WheatherClientTests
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

            var client = new WeatherClient(httpClient, configuration);

            // Act
            var weather = await client.GetWeatherAsync(
                37.98m, 23.72m, CancellationToken.None);

            // Assert
            Assert.Contains("lat=37.98", handler.Query);
            Assert.Contains("lon=23.72", handler.Query);
            Assert.Contains("units=metric", handler.Query);
            Assert.Equal(18.5m, weather.TemperatureCelsius);
        }

        private class WeatherResponseHandler : HttpMessageHandler
        {
            public string Query { get; private set; } = string.Empty;

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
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
