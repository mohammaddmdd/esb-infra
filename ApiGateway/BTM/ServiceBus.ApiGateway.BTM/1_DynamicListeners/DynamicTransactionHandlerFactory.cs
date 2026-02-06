using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.DynamicListeners
{
    public class DynamicTransactionHandlerFactory : IScopeLifeCycleMessageHandler<DynamicMessage>
    {
        private readonly BatchTransactionHandlerFactory _transactionHandlerFactory;
        public DynamicTransactionHandlerFactory(BatchTransactionHandlerFactory transactionHandlerFactory)  
        {
            _transactionHandlerFactory = transactionHandlerFactory;
        }

        public async Task HandleAsync(DynamicMessage toHandle, int retryCount = 0, string exQname = "")
        {
            await _transactionHandlerFactory.HandleAsync(toHandle, retryCount, exQname);
        }

    }

}
