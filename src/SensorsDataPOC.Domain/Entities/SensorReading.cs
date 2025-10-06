using SensorsDataPOC.Domain.ValueObjects;

namespace SensorsDataPOC.Domain.Entities
{
    public class SensorReading
    {
        public SensorId Id { get; private set; }
        public SensorType Type { get; private set; }
        public Timestamp Timestamp { get; private set; }
        public double Value { get; private set; }
        public DateTime InsertedAt { get; private set; }

        public SensorReading(SensorId id, SensorType type, Timestamp timestamp, double value)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Type = type ?? throw new ArgumentNullException(nameof(type));
            Timestamp = timestamp ?? throw new ArgumentNullException(nameof(timestamp));
            Value = value;
            InsertedAt = DateTime.UtcNow;
        }

        public static SensorReading Create(string sensorId, string sensorType, DateTime timestamp, double value)
        {
            return new SensorReading(
                new SensorId(sensorId),
                new SensorType(sensorType),
                new Timestamp(timestamp),
                value
            );
        }
    }
}
