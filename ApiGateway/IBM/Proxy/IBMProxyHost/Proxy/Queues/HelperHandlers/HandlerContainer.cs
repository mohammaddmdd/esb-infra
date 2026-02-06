using IBMProxy.Queues;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace IBMProxy.Queues.HelperHandlers
{
    public class HandlerContainer : IHandlerFinder
    {
        private List<Handler> _handlers = [];
        public readonly IProxyQueueHandlerFactory _queueHandlerFactory;
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _appsetting;
        private List<ProxyQueue> _proxyQueues;
		private readonly ILogger<HandlerContainer>  _logger;
		public HandlerContainer(IServiceProvider serviceProvider, ILogger<HandlerContainer> logger)
		{
			_serviceProvider = serviceProvider;
			_queueHandlerFactory = serviceProvider.GetService<IProxyQueueHandlerFactory>();
			_appsetting = serviceProvider.GetService<IConfiguration>();
			_logger = logger;
		}

		public void Bootstrap()
        {
            Fill();

            _proxyQueues?.ForEach(config =>
            {
                var handler = _queueHandlerFactory.Create(config.SourceType, this);
                if(handler.CreateProxyQueue(config))
                    _handlers.Add(new(config.ServiceName, config.ProxyCentralBank.InBondQueueName, config.SourceType, handler));
                else
					_logger.LogError($"error creating {config.ServiceName} consu,er or producer");
			});
        }

        private void Fill()
        {
            try
            {
                _proxyQueues = _appsetting.GetSection($"IBMProxy_IBMQueues").Get<List<ProxyQueue>>();
                var brokenData = _proxyQueues.Where(a => string.IsNullOrWhiteSpace(a.ProxyCentralBankStr)).ToList();
                _proxyQueues = _proxyQueues.Except(brokenData).ToList();
                _proxyQueues.ForEach(queue =>
                {
                    queue.ProxyCentralBank = queue.ProxyCentralBankStr.JsonDeserialize<IBMQueue>();
                    //queue.SourceQueue = queue.SourceQueueStr.JsonDeserialize<IBMQueue>();
                });
            }
            catch (Exception ex)
            {
				_logger.LogError(ex, $"error fetch or JsonDeserialize queueList. msg:{ex.Message}");
            }
        }

        public ProxyQueueHandler Find(string queuename, string serviceName, SourceType SourceType)
        {
            return _handlers?.Where(handler => handler.QueueName == queuename && handler.serviceName == serviceName && handler.SourceType != SourceType).FirstOrDefault()?.ProxyHandler;
        }
        
        public ProxyQueueHandler Find(string serviceName)
        {
            return _handlers?.Where(handler => handler.serviceName == serviceName && handler.SourceType == SourceType.CentralBank).FirstOrDefault()?.ProxyHandler;
        }

    }
}
