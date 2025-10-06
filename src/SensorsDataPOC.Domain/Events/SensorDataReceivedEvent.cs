using SensorsDataPOC.Domain.Entities;

namespace SensorsDataPOC.Domain.Events
{
    public class SensorDataReceivedEvent
    {
        public SensorReading Reading { get; }
        public DateTime OccurredAt { get; }

        public SensorDataReceivedEvent(SensorReading reading)
        {
            Reading = reading;
            OccurredAt = DateTime.UtcNow;
        }
    }
}
