namespace ApiAggregation.Api.Models
{
    public class NewsArticle
    {
        public string Title { get; set; } = string.Empty;
        public DateTimeOffset PublishedAt { get; set; }
    }
}
