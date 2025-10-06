using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Domain.Entities;
using System.Collections.Concurrent;

namespace SensorsDataPOC.Infrastructure.Data.Repositories
{
    public class SensorRepository : ISensorRepository
    {
        private readonly ConcurrentQueue<SensorReading> _data = new();
        private readonly TimeSpan _retention = TimeSpan.FromHours(24);

        public Task AddAsync(SensorReading reading)
        {
            _data.Enqueue(reading);
            PurgeOldData();
            
            if (_data.Count > 100_000)
                _data.TryDequeue(out _);
                
            return Task.CompletedTask;
        }

        public Task<IEnumerable<SensorReading>> GetAllAsync()
        {
            return Task.FromResult(_data.ToArray().AsEnumerable());
        }

        public Task<SensorReading?> GetByIdAsync(string sensorId)
        {
            var reading = _data.FirstOrDefault(r => r.Id.Value == sensorId);
            return Task.FromResult(reading);
        }

        public Task<IEnumerable<SensorReading>> GetByTypeAsync(string sensorType)
        {
            var readings = _data.Where(r => r.Type.Value.ToLower() == sensorType.ToLower());
            return Task.FromResult(readings);
        }

        private void PurgeOldData()
        {
            while (_data.TryPeek(out var first) &&
                   first.InsertedAt < DateTime.UtcNow - _retention)
            {
                _data.TryDequeue(out _);
            }
        }
    }
}
