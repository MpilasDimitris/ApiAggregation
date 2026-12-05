using ApiAggregation.Api.Clients;
using ApiAggregation.Api.Models;

namespace ApiAggregation.Api.Managers
{
    public class AggregationManager
    {
        private readonly CountryClient _countryClient;

        public AggregationManager(CountryClient countryClient)
        {
            _countryClient = countryClient;
        }

        public async Task<AggregationResponse> GetAsync(
            string countryCode,
            CancellationToken cancellationToken)
        {
            var country = await _countryClient.GetCountryAsync(
                countryCode.ToUpperInvariant(),
                cancellationToken);

            return new AggregationResponse
            {
                Country = country
            };
        }
    }
}
