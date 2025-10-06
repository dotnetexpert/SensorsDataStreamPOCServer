using SensorsDataPOC.Domain.Entities;

namespace SensorsDataPOC.Application.Interfaces
{
    public interface ISensorRepository
    {
        Task AddAsync(SensorReading reading);
        Task<IEnumerable<SensorReading>> GetAllAsync();
        Task<SensorReading?> GetByIdAsync(string sensorId);
        Task<IEnumerable<SensorReading>> GetByTypeAsync(string sensorType);
    }
}
