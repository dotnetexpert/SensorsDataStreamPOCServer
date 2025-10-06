using SensorsDataPOC.Domain.Entities;
using SensorsDataPOC.Domain.Services;

namespace SensorsDataPOC.Infrastructure.Services
{
    public class StatsCalculationService : IStatsCalculationService
    {
        public AggregateStats CalculateStats(IEnumerable<SensorReading> readings)
        {
            var stats = new AggregateStats();

            foreach (var reading in readings)
            {
                var value = reading.Value;
                switch (reading.Type.Value.ToLower())
                {
                    case "temperature":
                        stats.Temperature.AddValue(value);
                        break;
                    case "humidity":
                        stats.Humidity.AddValue(value);
                        break;
                    case "pressure":
                        stats.Pressure.AddValue(value);
                        break;
                }
            }

            return stats;
        }
    }
}
