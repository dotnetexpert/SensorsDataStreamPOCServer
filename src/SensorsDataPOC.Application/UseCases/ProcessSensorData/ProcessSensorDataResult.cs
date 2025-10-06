namespace SensorsDataPOC.Application.UseCases.ProcessSensorData
{
    public class ProcessSensorDataResult
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public bool AlertTriggered { get; set; }
    }
}
