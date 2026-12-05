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

            return services;
        }
    }
}

