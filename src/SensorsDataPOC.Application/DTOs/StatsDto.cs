namespace SensorsDataPOC.Application.DTOs
{
    public class StatsDto
    {
        public SensorStatDto Temperature { get; set; } = new();
        public SensorStatDto Humidity { get; set; } = new();
        public SensorStatDto Pressure { get; set; } = new();
    }

    public class SensorStatDto
    {
        public double Average { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public int Count { get; set; }
    }
}
