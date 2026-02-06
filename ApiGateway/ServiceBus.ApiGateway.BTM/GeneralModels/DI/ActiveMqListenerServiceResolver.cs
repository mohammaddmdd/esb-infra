using System;
using Microsoft.Extensions.DependencyInjection;
using Spring.Messaging.Nms.Core;

namespace ServiceBus.ApiGateway.BTM.GeneralModels.DI
{
    public interface IActiveMqListenerServiceResolver
    {
        IMessageListener GetServiceByName(string name);
    }

    public class ActiveMqListenerServiceResolver : IActiveMqListenerServiceResolver
    {
        readonly IServiceProvider _serviceProvider;

        public ActiveMqListenerServiceResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IMessageListener GetServiceByName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            switch (name.ToLower())
            {
                case "trx": return _serviceProvider.GetService<TransactionListener>();
                case "trxex": return _serviceProvider.GetService<TransactionExListener>();
                default: return null;
            }
        }
    }
}
