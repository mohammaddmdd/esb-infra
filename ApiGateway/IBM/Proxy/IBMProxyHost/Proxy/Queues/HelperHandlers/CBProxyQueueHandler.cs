using ServiceBus.QueueProvider.Contract.IBM;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Options;
using IBMProxy.Configs;
using IBMProxy.Jobs.ESB;
using ServiceBus.ORMProvider.Interfaces;

namespace IBMProxy.Queues.HelperHandlers
{
    public class CBProxyQueueHandler : ProxyQueueHandler
	{
		public CBProxyQueueHandler(IIBMMessagingSterategyFactory iBMMessagingSterategyFactory, 
			IHandlerFinder handlerFinder, ILogger<CBProxyQueueHandler> logger,
			NodeControlManager nodeControlManager, DbConnectionOptions dbConnectionOptions, ESBAcceptedCodes esbAcceptedCodes,
			IDataBaseEngineHandler dataBaseEngineHandler, ESBJobOptions eSBJobOptions)
			: base(iBMMessagingSterategyFactory, handlerFinder, logger, nodeControlManager, dbConnectionOptions,
				  esbAcceptedCodes, dataBaseEngineHandler, eSBJobOptions) { }

		protected override string GetTypeAsString()
		{
			return $"CB{_serviceName}";
		}

	}
}
