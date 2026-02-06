using ServiceBus.QueueProvider.Contract.IBM;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.Core.Business.Options;
using IBMProxy.Configs;
using IBMProxy.Jobs.ESB;
using ServiceBus.ORMProvider.Interfaces;

namespace IBMProxy.Queues.HelperHandlers
{
    public class ProxyQueueHandlerFactory : IProxyQueueHandlerFactory
    {
        private readonly IIBMMessagingSterategyFactory _IBMMessagingSterategyFactory;
        private readonly ILogger<CoreProxyQueueHandler> _coreProxyLogger;
        private readonly ILogger<EsbProxyQueueHandler> _esbProxyLogger;
        private readonly ILogger<CBProxyQueueHandler> _CBProxyQueueHandlerLogger;
        private readonly NodeControlManager _nodeControlManager;
        private readonly DbConnectionOptions _dbConnectionOptions;
        private readonly ESBAcceptedCodes _esbAcceptedCodes;
		private readonly ESBJobOptions _ESBJobOptions;
		private readonly IDataBaseEngineHandler _dataBaseEngineHandler;

		public ProxyQueueHandlerFactory(IIBMMessagingSterategyFactory iBMMessagingSterategyFactory,
            ILogger<CoreProxyQueueHandler> coreProxyLogger, ILogger<CBProxyQueueHandler> CBProxyQueueHandlerLogger,
            ILogger<EsbProxyQueueHandler> esbProxyLogger, NodeControlManager nodeControlManager, 
            DbConnectionOptions dbConnectionOptions, ESBAcceptedCodes esbAcceptedCodes,
			IDataBaseEngineHandler dataBaseEngineHandler, ESBJobOptions eSBJobOptions)
		{
			_IBMMessagingSterategyFactory = iBMMessagingSterategyFactory;
			_coreProxyLogger = coreProxyLogger;
			_esbProxyLogger = esbProxyLogger;
			_nodeControlManager = nodeControlManager;
			_dbConnectionOptions = dbConnectionOptions;
			_esbAcceptedCodes = esbAcceptedCodes;
            _ESBJobOptions = eSBJobOptions;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _CBProxyQueueHandlerLogger = CBProxyQueueHandlerLogger;
        }

		public ProxyQueueHandler Create(SourceType type, IHandlerFinder handlerFinder)
        {
            if (type == SourceType.CentralBank)
                return new CBProxyQueueHandler(_IBMMessagingSterategyFactory, handlerFinder, _CBProxyQueueHandlerLogger,
					_nodeControlManager, _dbConnectionOptions, _esbAcceptedCodes, _dataBaseEngineHandler, _ESBJobOptions);

            if (type == SourceType.Core)
                return new CoreProxyQueueHandler(_IBMMessagingSterategyFactory, handlerFinder, _coreProxyLogger,
                    _nodeControlManager, _dbConnectionOptions, _esbAcceptedCodes, _dataBaseEngineHandler, _ESBJobOptions);

            if (type == SourceType.ESB)
                return new EsbProxyQueueHandler(_IBMMessagingSterategyFactory, handlerFinder, _esbProxyLogger, 
                    _nodeControlManager, _dbConnectionOptions, _esbAcceptedCodes, _dataBaseEngineHandler, _ESBJobOptions);

            throw new NotImplementedException();
        }
    }
}
