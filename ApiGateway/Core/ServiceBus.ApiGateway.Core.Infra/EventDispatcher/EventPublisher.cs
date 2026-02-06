namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public class EventPublisher : IEventPublisher
    {
        private readonly IEventAggregator _eventAggregator;

        public EventPublisher(IEventAggregator eventAggregator)
        {
            _eventAggregator = eventAggregator;
        }

        public void Publish<TEvent>(TEvent @event) where TEvent : IEvent
        {
            _eventAggregator.Publish(@event);
        }
    }
}
