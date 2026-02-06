namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public interface IEventListener
    {
        void Register<TEvent>(IEventHandler<TEvent> eventHandler) where TEvent : IEvent;
    }
}
