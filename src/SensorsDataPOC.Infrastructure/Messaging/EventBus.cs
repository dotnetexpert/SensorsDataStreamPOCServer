using Microsoft.AspNetCore.SignalR;
using SensorsDataPOC.Application.Interfaces;
using SensorsDataPOC.Domain.Events;
using SensorsDataPOC.Infrastructure.Messaging;

namespace SensorsDataPOC.Infrastructure.Messaging
{
    public class EventBus : IEventBus
    {
        private readonly IHubContext<SensorHub> _hubContext;

        public EventBus(IHubContext<SensorHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task PublishAsync<T>(T @event) where T : class
        {
            switch (@event)
            {
                case SensorDataReceivedEvent sensorEvent:
                    await _hubContext.Clients.All.SendAsync("ReceiveSensorData", sensorEvent.Reading);
                    break;
                case AlertTriggeredEvent alertEvent:
                    await _hubContext.Clients.All.SendAsync("ReceiveAlert", alertEvent.Alert);
                    break;
            }
        }
    }
}
