using SensorsDataPOC.Domain.Entities;

namespace SensorsDataPOC.Domain.Services
{
    public interface IStatsCalculationService
    {
        AggregateStats CalculateStats(IEnumerable<SensorReading> readings);
    }
}
