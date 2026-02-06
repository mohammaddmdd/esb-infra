namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public class EventListener : IEventListener
    {
        private readonly IEventAggregator _eventAggregator;

        public EventListener(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
        }

        public void Register<TEvent>(IEventHandler<TEvent> eventHandler) where TEvent : IEvent
        {
            _eventAggregator.Subscribe(eventHandler);
        }
    }
}
