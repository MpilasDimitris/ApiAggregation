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
    public class NewsClientTests
    {
        [Theory]
        [InlineData("""{"articles":[{"title":"Athens update","publishedAt":"2026-12-01T10:00:00Z"}]}""", 1)]
        [InlineData("""{"articles":[]}""", 0)]
        public async Task SearchAsync_ReturnsArticlesFromProvider(
            string json, int expectedCount)
        {
            var handler = new NewsResponseHandler(json);
            using var httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("https://example.test/")
            };

            var settings = new Dictionary<string, string?>
            {
                ["ExternalApis:NewsApi:ApiKey"] = "test-key"
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            using var cache = new MemoryCache(new MemoryCacheOptions());
            var client = new NewsClient(httpClient, configuration, cache);

            var articles = await client.SearchAsync("Athens Greece", CancellationToken.None);

            Assert.Contains("q=Athens%20Greece", handler.Query);
            Assert.Equal("test-key", handler.ApiKey);
            Assert.Equal(expectedCount, articles.Count);

            if (expectedCount == 1)
            {
                var article = Assert.Single(articles);
                Assert.Equal("Athens update", article.Title);
                Assert.Equal(
                    new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
                    article.PublishedAt);
            }
            var cachedArticles = await client.SearchAsync(" Athens Greece ", CancellationToken.None);

            Assert.Equal(expectedCount, cachedArticles.Count);
            Assert.Equal(1, handler.CallCount);

            // Different term: send a new request.
            await client.SearchAsync("Thessaloniki", CancellationToken.None);
            Assert.Equal(2, handler.CallCount);
        }

        private class NewsResponseHandler : HttpMessageHandler
        {
            private readonly string _json;

            public string Query { get; private set; } = string.Empty;
            public int CallCount { get; private set; }
            public string? ApiKey { get; private set; }

            public NewsResponseHandler(string json)
            {
                _json = json;
            }

            protected override Task<HttpResponseMessage> SendAsync(
                HttpRequestMessage request,
                CancellationToken cancellationToken)
            {
                CallCount++;
                Query = request.RequestUri!.Query;
                ApiKey = request.Headers.GetValues("X-Api-Key").Single();

                var response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(_json, Encoding.UTF8, "application/json")
                };

                return Task.FromResult(response);
            }
        }
    }
}
