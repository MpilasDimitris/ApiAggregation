using ApiAggregation.Api.Models;
using System.Text.Json;

namespace ApiAggregation.Api.Clients
{
    public class NewsClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public NewsClient(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<List<NewsArticle>> SearchAsync(
            string searchTerm,
            CancellationToken cancellationToken)
        {
            var apiKey = _configuration["ExternalApis:NewsApi:ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("The NewsAPI key is missing.");
            }

            var query = Uri.EscapeDataString(searchTerm);
            var path = $"v2/everything?q={query}&pageSize=10&sortBy=publishedAt";

            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Add("X-Api-Key", apiKey);

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<NewsApiResponse>(
                cancellationToken: cancellationToken);

            return result?.Articles
                ?? throw new JsonException("NewsAPI response is missing its articles list.");
        }

        private sealed class NewsApiResponse
        {
            public List<NewsArticle>? Articles { get; set; }
        }
    }
}
