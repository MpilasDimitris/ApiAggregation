using ApiAggregation.Api.Models;

namespace ApiAggregation.Api.Managers
{
    public static class NewsArticleQuery
    {
        public static List<NewsArticle> Apply(IEnumerable<NewsArticle> articles, DateTimeOffset? publishedFrom, string newsOrder)
        {
            if (publishedFrom.HasValue)
            {
                articles = articles.Where(a => a.PublishedAt >= publishedFrom.Value);
            }

            var ordered = newsOrder == "oldest" ? articles.OrderBy(a => a.PublishedAt) : articles.OrderByDescending(a => a.PublishedAt);

            return ordered.ThenBy(a => a.Title, StringComparer.Ordinal).ToList();
        }
    }
}
