using System.Collections.Concurrent;
using System.Linq;

namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public class EventAggregator : IEventAggregator
    {
        private readonly ConcurrentBag<object> _subscribers;
        public EventAggregator()
        {
            _subscribers = new ConcurrentBag<object>();
        }
        public void Publish<TEvent>(TEvent eventToPublish) where TEvent : IEvent
        {
            var handlers = _subscribers.Where(item => item is IEventHandler<TEvent>).OfType<IEventHandler<TEvent>>().ToList();
            foreach (var handler in handlers)
                handler.Handle(eventToPublish);
        }

        public void Subscribe<TEvent>(IEventHandler<TEvent> eventHandler) where TEvent : IEvent
        {
            _subscribers.Add(eventHandler);
        }
    }
}
