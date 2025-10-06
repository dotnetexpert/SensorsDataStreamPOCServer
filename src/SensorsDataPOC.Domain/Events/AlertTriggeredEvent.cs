using SensorsDataPOC.Domain.Entities;

namespace SensorsDataPOC.Domain.Events
{
    public class AlertTriggeredEvent
    {
        public Alert Alert { get; }
        public DateTime OccurredAt { get; }

        public AlertTriggeredEvent(Alert alert)
        {
            Alert = alert;
            OccurredAt = DateTime.UtcNow;
        }
    }
}
