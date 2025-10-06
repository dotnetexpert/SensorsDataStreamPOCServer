using SensorsDataPOC.Domain.Entities;

namespace SensorsDataPOC.Domain.Services
{
    public interface IAlertRuleService
    {
        Alert? CreateAlertIfNeeded(SensorReading reading);
    }
}
