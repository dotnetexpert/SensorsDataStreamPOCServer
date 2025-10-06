using SensorsDataPOC.Domain.Events;

namespace SensorsDataPOC.Application.Interfaces
{
    public interface IEventBus
    {
        Task PublishAsync<T>(T @event) where T : class;
    }
}
