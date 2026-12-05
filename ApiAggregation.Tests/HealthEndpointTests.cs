using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;


namespace ApiAggregation.Tests
{
    public class HealthEndpointTests
    {
        [Fact]
        public async Task GetHealth_ReturnsOkWithHealthyStatus()
        {
            // Arrange
            using var factory = new WebApplicationFactory<Program>();
            using var client = factory.CreateClient();

            // Act
            using var response = await client.GetAsync("/api/health");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(body);

            Assert.Equal("Healthy", json.RootElement.GetProperty("status").GetString());
        }
    }
}