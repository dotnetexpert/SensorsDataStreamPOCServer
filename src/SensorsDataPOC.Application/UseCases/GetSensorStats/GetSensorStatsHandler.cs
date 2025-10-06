using MediatR;
using SensorsDataPOC.Application.DTOs;
using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Domain.Services;

namespace SensorsDataPOC.Application.UseCases.GetSensorStats
{
    public class GetSensorStatsHandler : IRequestHandler<GetSensorStatsQuery, StatsDto>
    {
        private readonly ISensorRepository _sensorRepository;
        private readonly IStatsCalculationService _statsService;

        public GetSensorStatsHandler(
            ISensorRepository sensorRepository,
            IStatsCalculationService statsService)
        {
            _sensorRepository = sensorRepository;
            _statsService = statsService;
        }

        public async Task<StatsDto> Handle(GetSensorStatsQuery request, CancellationToken cancellationToken)
        {
            var readings = await _sensorRepository.GetAllAsync();
            var stats = _statsService.CalculateStats(readings);

            return new StatsDto
            {
                Temperature = new SensorStatDto
                {
                    Average = stats.Temperature.Average,
                    Min = stats.Temperature.Min,
                    Max = stats.Temperature.Max,
                    Count = stats.Temperature.Count
                },
                Humidity = new SensorStatDto
                {
                    Average = stats.Humidity.Average,
                    Min = stats.Humidity.Min,
                    Max = stats.Humidity.Max,
                    Count = stats.Humidity.Count
                },
                Pressure = new SensorStatDto
                {
                    Average = stats.Pressure.Average,
                    Min = stats.Pressure.Min,
                    Max = stats.Pressure.Max,
                    Count = stats.Pressure.Count
                }
            };
        }
    }
}
