namespace SensorsDataPOC.Domain.ValueObjects
{
    public record SensorType(string Value)
    {
        public static implicit operator string(SensorType sensorType) => sensorType.Value;
        public static implicit operator SensorType(string value) => new(value);
        
        public override string ToString() => Value;
        
        public static SensorType Temperature => new("temperature");
        public static SensorType Humidity => new("humidity");
        public static SensorType Pressure => new("pressure");
    }
}
