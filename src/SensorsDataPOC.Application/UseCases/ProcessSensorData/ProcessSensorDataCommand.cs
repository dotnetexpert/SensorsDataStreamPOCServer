using MediatR;

namespace SensorsDataPOC.Application.UseCases.ProcessSensorData
{
    public class ProcessSensorDataCommand : IRequest<ProcessSensorDataResult>
    {
        public string SensorId { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double Value { get; set; }
    }
}
