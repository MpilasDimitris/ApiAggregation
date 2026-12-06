using System.Net;
using System.Text;
using System.Text.Json;
using ApiAggregation.Api.Clients;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ApiAggregation.Tests
{
    public class AggregationFailureTests
    {
        [Theory]
        [InlineData("/api/aggregation?countryCode=GR", 503)]
        [InlineData("/api/aggregation?countryCode=GR&searchTerm=Athens", 200)]
        public async Task Get_WhenCountryFails_UsesOtherRequestedResults(
            string path, int expectedStatus)
        {
            using var original = new WebApplicationFactory<Program>();
            using var factory = original.WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ExternalApis:NewsApi:ApiKey", "test-key");

                builder.ConfigureTestServices(services =>
                {
                    services.AddHttpClient<CountryClient>()
                        .ConfigurePrimaryHttpMessageHandler(() =>
                            new StubHandler(HttpStatusCode.ServiceUnavailable, "{}"));

                    services.AddHttpClient<NewsClient>()
                        .ConfigurePrimaryHttpMessageHandler(() =>
                            new StubHandler(HttpStatusCode.OK, """{"articles":[]}"""));

                    TestJwt.Configure(services);
                });
            });

            using var client = factory.CreateClient();
            TestJwt.Authorize(client);
            using var response = await client.GetAsync(path);
            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

            Assert.Equal(expectedStatus, (int)response.StatusCode);

            var body = json.RootElement;
            Assert.Equal(JsonValueKind.Null, body.GetProperty("country").ValueKind);
            Assert.Contains(
                "Country data is currently unavailable.",
                body.GetProperty("warnings").EnumerateArray().Select(w => w.GetString()));

            if (expectedStatus == 200)
            {
                Assert.Equal(0, body.GetProperty("news").GetArrayLength());
            }
        }

        [Fact]
        public async Task Get_WhenWeatherResponseHasNoTemperature_ReturnsCountryWithWarning()
        {
            // Arrange
            using var original = new WebApplicationFactory<Program>();
            using var factory = original.WithWebHostBuilder(builder =>
            {
                builder.UseSetting("ExternalApis:OpenWeather:ApiKey", "test-key");

                builder.ConfigureTestServices(services =>
                {
                    services.AddHttpClient<CountryClient>()
                        .ConfigurePrimaryHttpMessageHandler(() => new StubHandler(
                            HttpStatusCode.OK,
                            """[{},[{"iso2Code":"GR","name":"Greece","capitalCity":"Athens"}]]"""));

                    services.AddHttpClient<WeatherClient>()
                        .ConfigurePrimaryHttpMessageHandler(() => new StubHandler(
                            HttpStatusCode.OK, "{}"));

                    TestJwt.Configure(services);
                });
            });

            using var client = factory.CreateClient();
            TestJwt.Authorize(client);

            // Act
            using var response = await client.GetAsync(
                "/api/aggregation?countryCode=GR&latitude=37.98&longitude=23.72");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var body = json.RootElement;

            Assert.Equal("Greece", body.GetProperty("country").GetProperty("name").GetString());
            Assert.Equal(JsonValueKind.Null, body.GetProperty("weather").ValueKind);
            Assert.Contains(
                "Weather data is currently unavailable.",
                body.GetProperty("warnings").EnumerateArray().Select(w => w.GetString()));
        }

        private sealed class StubHandler : HttpMessageHandler
        {
            private readonly HttpStatusCode _status;
            private readonly string _json;

            public StubHandler(HttpStatusCode status, string json)
            {
                _status = status;
                _json = json;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                var response = new HttpResponseMessage(_status)
                {
                    Content = new StringContent(_json, Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }
    }
}