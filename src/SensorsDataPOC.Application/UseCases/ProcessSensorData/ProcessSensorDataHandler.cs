using MediatR;
using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Domain.Entities;
using SensorsDataPOC.Domain.Services;

namespace SensorsDataPOC.Application.UseCases.ProcessSensorData
{
    public class ProcessSensorDataHandler : IRequestHandler<ProcessSensorDataCommand, ProcessSensorDataResult>
    {
        private readonly ISensorRepository _sensorRepository;
        private readonly IAlertRuleService _alertService;
        private readonly IEventBus _eventBus;

        public ProcessSensorDataHandler(
            ISensorRepository sensorRepository,
            IAlertRuleService alertService,
            IEventBus eventBus)
        {
            _sensorRepository = sensorRepository;
            _alertService = alertService;
            _eventBus = eventBus;
        }

        public async Task<ProcessSensorDataResult> Handle(ProcessSensorDataCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var reading = SensorReading.Create(
                    request.SensorId,
                    request.SensorType,
                    request.Timestamp,
                    request.Value
                );

                await _sensorRepository.AddAsync(reading);

                var alert = _alertService.CreateAlertIfNeeded(reading);
                if (alert != null)
                {
                    await _eventBus.PublishAsync(new Domain.Events.AlertTriggeredEvent(alert));
                }

                await _eventBus.PublishAsync(new Domain.Events.SensorDataReceivedEvent(reading));

                return new ProcessSensorDataResult
                {
                    Success = true,
                    AlertTriggered = alert != null
                };
            }
            catch (Exception ex)
            {
                return new ProcessSensorDataResult
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}
