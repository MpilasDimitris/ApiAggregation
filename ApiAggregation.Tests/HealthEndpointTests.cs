using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Xunit;


namespace ApiAggregation.Tests
{
    public class HealthEndpointTests
    {
        [Fact]
        public async Task GetHealth_ReturnsOkWithHealthyStatus()
        {
            // Arrange
            using var original = new WebApplicationFactory<Program>();
            using var factory = original.WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services => TestJwt.Configure(services));
            });

            using var client = factory.CreateClient();
            TestJwt.Authorize(client);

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