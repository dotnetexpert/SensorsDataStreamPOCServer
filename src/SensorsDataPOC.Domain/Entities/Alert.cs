using SensorsDataPOC.Domain.ValueObjects;

namespace SensorsDataPOC.Domain.Entities
{
    public class Alert
    {
        public Guid Id { get; private set; }
        public SensorId SensorId { get; private set; }
        public SensorType SensorType { get; private set; }
        public double Value { get; private set; }
        public string Message { get; private set; }
        public DateTime TriggeredAt { get; private set; }
        public bool IsResolved { get; private set; }

        public Alert(SensorId sensorId, SensorType sensorType, double value, string message)
        {
            Id = Guid.NewGuid();
            SensorId = sensorId;
            SensorType = sensorType;
            Value = value;
            Message = message;
            TriggeredAt = DateTime.UtcNow;
            IsResolved = false;
        }

        public void Resolve()
        {
            IsResolved = true;
        }
    }
}
