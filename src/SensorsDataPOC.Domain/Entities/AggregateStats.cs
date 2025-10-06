namespace SensorsDataPOC.Domain.Entities
{
    public class AggregateStats
    {
        public SensorStats Temperature { get; private set; } = new();
        public SensorStats Humidity { get; private set; } = new();
        public SensorStats Pressure { get; private set; } = new();

        public void Reset()
        {
            Temperature.Reset();
            Humidity.Reset();
            Pressure.Reset();
        }
    }
}
