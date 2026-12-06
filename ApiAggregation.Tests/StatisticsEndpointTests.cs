using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ApiAggregation.Api.Clients;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace ApiAggregation.Tests
{
    public class StatisticsEndpointTests
    {
        [Fact]
        public async Task GetStatistics_CountsOneProviderCall_ForTwoCountryRequests()
        {
            using var original = new WebApplicationFactory<Program>();
            using var factory = original.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.AddHttpClient<CountryClient>()
                        .ConfigurePrimaryHttpMessageHandler(() => new GreeceHandler());

                    TestJwt.Configure(services);
                });
            });

            using var client = factory.CreateClient();
            TestJwt.Authorize(client);
            const string path = "/api/aggregation?countryCode=GR";

            var first = await client.GetFromJsonAsync<JsonElement>(path);
            var second = await client.GetFromJsonAsync<JsonElement>(path);

            Assert.Equal("Greece", first.GetProperty("country").GetProperty("name").GetString());
            Assert.Equal("Greece", second.GetProperty("country").GetProperty("name").GetString());

            var statistics = await client.GetFromJsonAsync<JsonElement>("/api/statistics");
            var provider = Assert.Single(statistics.EnumerateArray());

            Assert.Equal("country", provider.GetProperty("provider").GetString());
            Assert.Equal(1L, provider.GetProperty("totalRequests").GetInt64());
        }

        private sealed class GreeceHandler : HttpMessageHandler
        {
            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request, CancellationToken cancellationToken)
            {
                const string json = """
                    [
                      {"total": 1},
                      [{"iso2Code": "GR", "name": "Greece", "capitalCity": "Athens"}]
                    ]
                    """;

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }
    }
}