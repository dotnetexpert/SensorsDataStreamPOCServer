using MediatR;
using SensorsDataPOC.Application.DTOs;
using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Application.UseCases.GetSensorStats;
using SensorsDataPOC.Application.UseCases.ProcessSensorData;

namespace SensorsDataPOC.Infrastructure.Services
{
    public class SensorApplicationService : ISensorApplicationService
    {
        private readonly IMediator _mediator;

        public SensorApplicationService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<SensorReadingDto> ProcessSensorDataAsync(string sensorId, string sensorType, DateTime timestamp, double value)
        {
            var command = new ProcessSensorDataCommand
            {
                SensorId = sensorId,
                SensorType = sensorType,
                Timestamp = timestamp,
                Value = value
            };

            var result = await _mediator.Send(command);
            
            return new SensorReadingDto
            {
                SensorId = sensorId,
                SensorType = sensorType,
                Timestamp = timestamp,
                Value = value,
                InsertedAt = DateTime.UtcNow
            };
        }

        public async Task<StatsDto> GetStatsAsync()
        {
            var query = new GetSensorStatsQuery();
            return await _mediator.Send(query);
        }
    }
}
