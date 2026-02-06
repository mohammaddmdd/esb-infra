using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public class BatchTransactionHandlerFactory : IScopeLifeCycleMessageHandler<BatchTransaction> 
    {
        private readonly ISingleTransactionProcessor _singleTransactionProcessor;
        private readonly ILogger<BatchTransactionHandler> _logger;
        private readonly ITransactionExceptionHandler _exceptionHandler;
        private readonly IActiveMqDynamicHandler _activeMqHandler;

        public BatchTransactionHandlerFactory(ISingleTransactionProcessor singleTransactionProcessor,
            ITransactionExceptionHandler exceptionHandler, IActiveMqDynamicHandler activeMqHandler,
            ILogger<BatchTransactionHandler> logger)
        {
            _singleTransactionProcessor = singleTransactionProcessor;
            _exceptionHandler = exceptionHandler;
            _activeMqHandler = activeMqHandler;
            _logger = logger;
        }

        public async Task HandleAsync(BatchTransaction toHandle, int retryCount = 0, string exQname = "")
        {
            var batchTransactionHandler = new BatchTransactionHandler(_singleTransactionProcessor, _logger, _exceptionHandler, exQname);

            if (toHandle.IsSync)
            {
                var handlerWithSyncReplyDecorator = new BatchTransactionHandlerWithSyncReplyDecorator(_activeMqHandler, batchTransactionHandler);
                await handlerWithSyncReplyDecorator.HandleAsync(toHandle, retryCount);
            }

            else
            {
                await batchTransactionHandler.HandleAsync(toHandle, retryCount);
            }
        }
    }
}
