using System;

namespace ServiceBus.ApiGateway.Core.Infra.EventDispatcher
{
    public class DelegateEventHandler<TEvent> : IEventHandler<TEvent> where TEvent : IEvent
    {
        private readonly Action<TEvent> _action;

        public DelegateEventHandler(Action<TEvent> action)
        {
            _action = action;
        }

        public void Handle(TEvent eventToPublish)
        {
            _action(eventToPublish);
        }
    }
}
