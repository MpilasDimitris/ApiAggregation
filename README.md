# API Aggregation

An ASP.NET Core 8 API that returns country information from the World Bank, current weather from OpenWeather, and articles from NewsAPI in a single JSON response. A caller can request just the country or include weather and news in the same request.

## Run locally

Install the .NET 8 SDK. Clone the repository and open a terminal in the directory containing `ApiAggregation.Api.sln`.

1. Set your OpenWeather and NewsAPI keys for local development. Replace the placeholders with your own keys. The country-only request works without either key.

   ```shell
   dotnet user-secrets set "ExternalApis:OpenWeather:ApiKey" "<your-openweather-key>" --project ApiAggregation.Api
   dotnet user-secrets set "ExternalApis:NewsApi:ApiKey" "<your-newsapi-key>" --project ApiAggregation.Api
   ```

2. Build the solution and run the tests. The tests use simulated provider responses and can run without live API keys.

   ```shell
   dotnet build ApiAggregation.Api.sln
   dotnet test ApiAggregation.Api.sln --no-build
   ```

3. Start the API using the HTTP development profile.

   ```shell
   dotnet run --project ApiAggregation.Api --launch-profile http
   ```

Open [Swagger UI](http://localhost:5018/swagger) and try `GET /api/health`. It returns `{"status":"Healthy"}`. The provider base URLs are configured under `ExternalApis` in the API project's `appsettings.json`.

## Get aggregated data

`GET /api/aggregation` accepts these query parameters.

| Parameter | Meaning |
| --- | --- |
| `countryCode` | Required two-letter country code, for example `GR`. |
| `latitude`, `longitude` | Supply both to request weather. Latitude ranges from −90 to 90 and longitude from −180 to 180. |
| `searchTerm` | Supply a search term of up to 100 characters to request news. |
| `publishedFrom` | Inclusive lower bound on article publication time. Use an ISO 8601 timestamp such as `2026-01-01T00:00:00Z`. |
| `newsOrder` | Sort articles by publication time. Accepts `newest` (default) or `oldest`. |

For a first request, open [country information for Greece](http://localhost:5018/api/aggregation?countryCode=GR). To call all three providers, use the following request with the API running locally.

```shell
curl "http://localhost:5018/api/aggregation?countryCode=GR&latitude=37.98&longitude=23.72&searchTerm=Athens&newsOrder=newest"
```

Example response with illustrative weather and news values:

```json
{
  "country": { "countryCode": "GR", "name": "Greece", "capitalCity": "Athens" },
  "weather": { "temperatureCelsius": 18.5 },
  "news": [{ "title": "Athens update", "publishedAt": "2026-12-01T10:00:00Z" }],
  "warnings": []
}
```

### How failures appear to the caller

| HTTP status | Example |
| --- | --- |
| 200 | All requested providers succeed, or at least one succeeds and the API returns partial results. A failed provider has a null result and a warning. A successful news search with no articles returns an empty list. |
| 400 | The caller supplies latitude without longitude, an invalid country code format, or an unsupported sort order. |
| 503 | All requested providers fail. The response includes provider warnings. |

For example, when a caller requests country and weather and OpenWeather times out, a successful World Bank response still produces HTTP 200:

```json
{
  "country": { "countryCode": "GR", "name": "Greece", "capitalCity": "Athens" },
  "weather": null,
  "news": null,
  "warnings": ["Weather data is currently unavailable."]
}
```

## Inspect request statistics

Open [provider statistics](http://localhost:5018/api/statistics) after an aggregation request. Each entry reports the provider's outgoing request count and average elapsed time, with the same metrics for each observed speed bucket. The bucket boundaries are under 100 ms for fast, 100 through 200 ms for average, and over 200 ms for slow.

```json
[
  {
    "provider": "country",
    "totalRequests": 2,
    "averageMilliseconds": 90,
    "buckets": [
      { "bucket": "fast", "requestCount": 1, "averageMilliseconds": 36 },
      { "bucket": "average", "requestCount": 1, "averageMilliseconds": 144 }
    ]
  }
]
```

To see the cache in action, start a fresh API instance and request Greece twice. The country request count should stay at one after the second request. Successful country lookups are cached for two hours, weather for 15 minutes, and news for 45 minutes. Statistics and cache entries live in memory in each application instance and reset when it restarts.

## Implementation and tests

The aggregation controller validates input and chooses the HTTP status. The manager starts the requested provider operations before awaiting them together and assembles the response. Each typed HTTP client handles one provider's request format, response mapping and caching. An outgoing HTTP handler times each provider call, including failed attempts. A shared thread-safe repository accumulates the measurements.

The xUnit project covers provider response mapping, cache reuse, article filtering and sorting, partial failures, health and statistics endpoints, and concurrent updates to the statistics repository.
