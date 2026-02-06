namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public interface IEventPublisher
    {
        void Publish<TEvent>(TEvent @event) where TEvent : IEvent;
    }
}
