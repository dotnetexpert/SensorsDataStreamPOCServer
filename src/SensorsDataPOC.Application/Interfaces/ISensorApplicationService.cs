using SensorsDataPOC.Application.DTOs;

namespace SensorsDataPOC.Application.Interfaces
{
    public interface ISensorApplicationService
    {
        Task<SensorReadingDto> ProcessSensorDataAsync(string sensorId, string sensorType, DateTime timestamp, double value);
        Task<StatsDto> GetStatsAsync();
    }
}
