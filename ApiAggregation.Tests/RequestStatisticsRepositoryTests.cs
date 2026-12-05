using ApiAggregation.Api.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiAggregation.Tests
{
    public class RequestStatisticsRepositoryTests
    {
        [Fact]
        public void Record_GroupsDurationsByProviderAndSpeed()
        {
            var repository = new RequestStatisticsRepository();

            repository.Record("news", TimeSpan.FromMilliseconds(99));
            repository.Record("news", TimeSpan.FromMilliseconds(100));
            repository.Record("news", TimeSpan.FromMilliseconds(200));
            repository.Record("news", TimeSpan.FromMilliseconds(201));
            repository.Record("weather", TimeSpan.FromMilliseconds(120));

            var rows = repository.GetAll();

            Assert.Equal(4, rows.Count);

            var news = rows.Where(row => row.Provider == "news")
                .ToDictionary(row => row.Bucket);

            Assert.Equal(99d, news["fast"].AverageMilliseconds);
            Assert.Equal(2L, news["average"].RequestCount);
            Assert.Equal(150d, news["average"].AverageMilliseconds);
            Assert.Equal(201d, news["slow"].AverageMilliseconds);

            var weather = Assert.Single(rows.Where(row => row.Provider == "weather"));
            Assert.Equal(1L, weather.RequestCount);
            Assert.Equal(120d, weather.AverageMilliseconds);
        }

        [Fact]
        public void Record_KeepsEveryMeasurement_WhenCallsFinishConcurrently()
        {
            var repository = new RequestStatisticsRepository();

            Parallel.For(0, 1000, _ =>
                repository.Record("news", TimeSpan.FromMilliseconds(50)));

            var row = Assert.Single(repository.GetAll());

            Assert.Equal(1000L, row.RequestCount);
            Assert.Equal(50000d, row.TotalMilliseconds);
            Assert.Equal(50d, row.AverageMilliseconds);
        }
    }
}
