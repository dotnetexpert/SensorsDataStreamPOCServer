namespace SensorsDataPOC.Application.DTOs
{
    public class SensorReadingDto
    {
        public string SensorId { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double Value { get; set; }
        public DateTime InsertedAt { get; set; }
    }
}
