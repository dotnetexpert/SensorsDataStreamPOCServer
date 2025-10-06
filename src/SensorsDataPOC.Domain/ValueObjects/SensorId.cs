namespace SensorsDataPOC.Domain.ValueObjects
{
    public record SensorId(string Value)
    {
        public static implicit operator string(SensorId sensorId) => sensorId.Value;
        public static implicit operator SensorId(string value) => new(value);
        
        public override string ToString() => Value;
    }
}
