using ApiAggregation.Api.Clients;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ApiAggregation.Tests
{
    public class CountryClientTests
    {
        [Fact]
        public async Task GetCountryAsync_ReturnsCountryInfo_ForGreece()
        {
            // Arrange
            var handler = new GreeceResponseHandler();
            using var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example.test/")
            };

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var client = new CountryClient(httpClient, cache);

            // Act
            var country = await client.GetCountryAsync("GR", CancellationToken.None);

            // Assert
            Assert.Equal(HttpMethod.Get, handler.RequestMethod);
            Assert.Equal("/v2/country/GR?format=json", handler.RequestPath);

            Assert.NotNull(country);
            Assert.Equal("GR", country.CountryCode);
            Assert.Equal("Greece", country.Name);
            Assert.Equal("Athens", country.CapitalCity);
        }

        private class GreeceResponseHandler : HttpMessageHandler
        {
            public HttpMethod? RequestMethod { get; private set; }
            public string? RequestPath { get; private set; }
            public int CallCount { get; private set; }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                CallCount++;
                RequestMethod = request.Method;
                RequestPath = request.RequestUri?.PathAndQuery;

                const string json = """
                    [
                      { "page": 1, "total": 1 },
                      [
                        {
                          "id": "GRC",
                          "iso2Code": "GR",
                          "name": "Greece",
                          "capitalCity": "Athens"
                        }
                      ]
                    ]
                    """;

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }

        [Fact]
        public async Task GetCountryAsync_ReusesCachedCountry_ForTheSameCode()
        {
            var handler = new GreeceResponseHandler();

            using var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example.test/")
            };
            using var cache = new MemoryCache(new MemoryCacheOptions());

            var client = new CountryClient(httpClient, cache);

            var first = await client.GetCountryAsync("gr", CancellationToken.None);
            var second = await client.GetCountryAsync("GR", CancellationToken.None);

            Assert.Equal("Greece", first?.Name);
            Assert.Equal("Greece", second?.Name);
            Assert.Equal(1, handler.CallCount);
        }
    }
}
