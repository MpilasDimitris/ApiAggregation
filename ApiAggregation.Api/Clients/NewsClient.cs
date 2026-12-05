using ApiAggregation.Api.Models;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace ApiAggregation.Api.Clients
{
    public class NewsClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;

        public NewsClient(HttpClient httpClient, IConfiguration configuration, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _cache = cache;
        }

        public async Task<List<NewsArticle>> SearchAsync(string searchTerm, CancellationToken cancellationToken)
        {
            var term = searchTerm.Trim();
            var cacheKey = ("news", term);

            if (_cache.TryGetValue<List<NewsArticle>>(cacheKey, out var cachedArticles) && cachedArticles is not null)
            {
                return cachedArticles;
            }

            var apiKey = _configuration["ExternalApis:NewsApi:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("The NewsAPI key is missing.");
            }

            var query = Uri.EscapeDataString(term);
            var path = $"v2/everything?q={query}&pageSize=10&sortBy=publishedAt";

            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Add("X-Api-Key", apiKey);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<NewsApiResponse>(cancellationToken: cancellationToken);

            var articles = result?.Articles ?? throw new JsonException("NewsAPI response is missing its articles list.");

            _cache.Set(cacheKey, articles, TimeSpan.FromMinutes(45));

            return articles;
        }

        private sealed class NewsApiResponse
        {
            public List<NewsArticle>? Articles { get; set; }
        }
    }
}
