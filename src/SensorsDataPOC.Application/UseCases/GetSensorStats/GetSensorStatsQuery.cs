using MediatR;
using SensorsDataPOC.Application.DTOs;

namespace SensorsDataPOC.Application.UseCases.GetSensorStats
{
    public class GetSensorStatsQuery : IRequest<StatsDto>
    {
    }
}
