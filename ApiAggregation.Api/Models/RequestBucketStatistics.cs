namespace ApiAggregation.Api.Models
{
    public sealed record RequestBucketStatistics(string Provider, string Bucket, long RequestCount, double TotalMilliseconds)
    {
        public double AverageMilliseconds => TotalMilliseconds / RequestCount;
    }
}
