namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public interface IEventHandler<TEvent> where TEvent : IEvent
    {
        void Handle(TEvent eventToPublish);
    }
}
