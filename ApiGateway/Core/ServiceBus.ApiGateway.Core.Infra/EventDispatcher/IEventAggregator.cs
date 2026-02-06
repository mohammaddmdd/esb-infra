namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public interface IEventAggregator
    {
        void Publish<TEvent>(TEvent eventToPublish) where TEvent : IEvent;
        void Subscribe<TEvent>(IEventHandler<TEvent> eventHandler) where TEvent : IEvent;
    }
}
