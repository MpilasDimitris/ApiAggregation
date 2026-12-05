using ApiAggregation.Api.Managers;
using ApiAggregation.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiAggregation.Tests
{
    public class NewsArticleQueryTests
    {
        [Theory]
        [InlineData("oldest", "At cutoff", "After cutoff")]
        [InlineData("newest", "After cutoff", "At cutoff")]
        public void Apply_FiltersByInclusiveDateAndOrdersResults(
            string order, string expectedFirst, string expectedSecond)
        {
            var cutoff = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

            var articles = new List<NewsArticle>
            {
                new() { Title = "After cutoff", PublishedAt = cutoff.AddHours(1) },
                new() { Title = "Before cutoff", PublishedAt = cutoff.AddMinutes(-1) },
                new() { Title = "At cutoff", PublishedAt = cutoff }
            };

            var result = NewsArticleQuery.Apply(articles, cutoff, order);

            Assert.Equal(
                new[] { expectedFirst, expectedSecond },
                result.Select(a => a.Title).ToArray());
        }
    }
}
