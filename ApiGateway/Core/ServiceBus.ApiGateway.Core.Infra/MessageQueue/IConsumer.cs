using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public interface IConsumer
    {
        void RespondAsyn<TRequest, TResponse>(Func<TRequest, Task<TResponse>> responder)
           where TRequest : class
           where TResponse : class;
        void RespondAsyn<TRequest, TResponse>(Func<TRequest, Task<TResponse>> responder, string queueName)
           where TRequest : class
           where TResponse : class;
        void ReceiveAsync<TRequest>(Func<TRequest, Task> onMessage, string queueName) 
            where TRequest : class;
    }
}
