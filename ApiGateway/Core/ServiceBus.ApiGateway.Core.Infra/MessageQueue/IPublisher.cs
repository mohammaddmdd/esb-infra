using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public interface IPublisher
    {
        Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest requestMessage)
          where TRequest : class
          where TResponse : class;
        Task<TResponse> RequestAsync<TRequest, TResponse>(TRequest requestMessage, string queueName)
           where TRequest : class
           where TResponse : class;
        Task SendAsync<TRequest>(TRequest request, string queueName)
            where TRequest : class;
    }
}
