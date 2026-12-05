using ApiAggregation.Api.Clients;

namespace ApiAggregation.Api.Extensions
{
    public static class ExternalApiRegistration
    {
        public static IServiceCollection AddExternalApiClients(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var baseUrl = configuration["ExternalApis:WorldBank:BaseUrl"];

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var baseAddress) ||
                baseAddress.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "ExternalApis:WorldBank:BaseUrl must be an absolute HTTPS URL.");
            }

            services.AddHttpClient<CountryClient>(client =>
            {
                client.BaseAddress = baseAddress;
                client.Timeout = TimeSpan.FromSeconds(5);
            });

            var weatherUrl = configuration["ExternalApis:OpenWeather:BaseUrl"];

            if (!Uri.TryCreate(weatherUrl, UriKind.Absolute, out var weatherAddress) ||
                weatherAddress.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "ExternalApis:OpenWeather:BaseUrl must be an absolute HTTPS URL.");
            }

            services.AddHttpClient<WeatherClient>(client =>
            {
                client.BaseAddress = weatherAddress;
                client.Timeout = TimeSpan.FromSeconds(5);
            })
            .RemoveAllLoggers();

            var newsUrl = configuration["ExternalApis:NewsApi:BaseUrl"];

            if (!Uri.TryCreate(newsUrl, UriKind.Absolute, out var newsAddress) ||
                newsAddress.Scheme != Uri.UriSchemeHttps)
            {
                throw new InvalidOperationException(
                    "ExternalApis:NewsApi:BaseUrl must be an absolute HTTPS URL.");
            }

            services.AddHttpClient<NewsClient>(client =>
            {
                client.BaseAddress = newsAddress;
                client.Timeout = TimeSpan.FromSeconds(5);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("ApiAggregation/1.0");
            });

            return services;
        }
    }
}

