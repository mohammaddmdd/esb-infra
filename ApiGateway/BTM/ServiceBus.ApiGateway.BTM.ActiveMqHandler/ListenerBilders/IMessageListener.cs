using Spring.Messaging.Nms.Core;
using System;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders
{
    public interface IMessageListener<T> : IMessageListener { }

    public interface IDisposableMessageListener<T> : IMessageListener<T>, IDisposable { }
}

