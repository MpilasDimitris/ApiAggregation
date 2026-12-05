namespace ApiAggregation.Api.Models
{
    public class AggregationResponse
    {
        public CountryInfo? Country { get; set; }
        public WeatherInfo? Weather { get; set; }
        public List<string> Warnings { get; set; } = new();
        public List<NewsArticle>? News { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public bool HasSuccessfulProvider { get; set; }
    }
}
