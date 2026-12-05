using ApiAggregation.Api.Models;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

namespace ApiAggregation.Api.Clients
{
    public class CountryClient
    {
        private readonly HttpClient _httpClient;
        private readonly IMemoryCache _cache;


        public CountryClient(HttpClient httpClient, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _cache = cache;
        }

        public async Task<CountryInfo?> GetCountryAsync(string countryCode, CancellationToken cancellationToken)
        {
            var normalizedCode = countryCode.ToUpperInvariant();
            var cacheKey = $"country:{normalizedCode}";

            if (_cache.TryGetValue<CountryInfo>(cacheKey, out var cachedCountry)
                && cachedCountry is not null)
            {
                return cachedCountry;
            }

            var code = Uri.EscapeDataString(normalizedCode);
            var path = $"v2/country/{code}?format=json";

            using var response = await _httpClient.GetAsync(path, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(
                stream, cancellationToken: cancellationToken);

            var root = document.RootElement;

            // World Bank returns [paging information, country list].
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() < 2)
            {
                throw new JsonException("Expected a World Bank response containing a country list.");
            }

            var countries = root[1];

            if (countries.ValueKind != JsonValueKind.Array)
            {
                throw new JsonException("Expected the country list to be an array.");
            }

            if (countries.GetArrayLength() == 0)
            {
                return null;
            }

            var country = countries[0];

            var countryInfo = new CountryInfo
            {
                CountryCode = country.GetProperty("iso2Code").GetString() ?? string.Empty,
                Name = country.GetProperty("name").GetString() ?? string.Empty,
                CapitalCity = country.GetProperty("capitalCity").GetString() ?? string.Empty
            };

            _cache.Set(cacheKey, countryInfo, TimeSpan.FromHours(2));

            return countryInfo;
        }
    }
}
