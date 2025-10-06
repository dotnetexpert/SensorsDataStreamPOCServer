using SensorsDataPOC.Domain.Entities;
using SensorsDataPOC.Domain.Services;

namespace SensorsDataPOC.Infrastructure.Services
{
    public class AlertRuleService : IAlertRuleService
    {
        private bool IsAnomaly(SensorReading reading)
        {
            return reading.Type.Value.ToLower() switch
            {
                "temperature" => reading.Value > 44,
                "humidity" => reading.Value < 15 || reading.Value > 95,
                "pressure" => reading.Value < 965 || reading.Value > 1045,
                _ => false
            };
        }

        public Alert? CreateAlertIfNeeded(SensorReading reading)
        {
            if (!IsAnomaly(reading))
                return null;

            var message = reading.Type.Value.ToLower() switch
            {
                "temperature" => $"Temperature anomaly detected: {reading.Value}°C",
                "humidity" => $"Humidity anomaly detected: {reading.Value}%",
                "pressure" => $"Pressure anomaly detected: {reading.Value} hPa",
                _ => $"Sensor anomaly detected: {reading.Value}"
            };

            return new Alert(reading.Id, reading.Type, reading.Value, message);
        }
    }
}
