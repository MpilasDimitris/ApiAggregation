using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ApiAggregation.Tests
{
    public class AggregationAuthenticationTests
    {
        [Theory]
        [InlineData("/api/aggregation?countryCode=GR")]
        [InlineData("/api/statistics")]
        [InlineData("/api/health")]
        public async Task GetProtectedEndpoint_WithoutToken_ReturnsUnauthorized(string path)
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            using var response = await client.GetAsync(path);

            // Assert
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}