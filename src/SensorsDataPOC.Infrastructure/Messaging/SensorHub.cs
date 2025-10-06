using Microsoft.AspNetCore.SignalR;
using SensorsDataPOC.Application.Interfaces;

namespace SensorsDataPOC.Infrastructure.Messaging
{
    public class SensorHub : Hub
    {
        private readonly ISensorApplicationService _sensorService;

        public SensorHub(ISensorApplicationService sensorService)
        {
            _sensorService = sensorService;
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", "Connected to Sensor Stream");
            await base.OnConnectedAsync();
        }

        public async Task GetLatestStats()
        {
            var stats = await _sensorService.GetStatsAsync();
            await Clients.Caller.SendAsync("ReceiveStats", stats);
        }
    }
}
