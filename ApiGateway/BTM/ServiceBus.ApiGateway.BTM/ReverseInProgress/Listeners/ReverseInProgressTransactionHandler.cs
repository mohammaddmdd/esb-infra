using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.ReverseInProgress.Listeners
{
    public class ReverseInProgressTransactionHandler : IScopeLifeCycleMessageHandler<ReverseInProgressTransaction> 
	{

		#region properties & constructors
		private readonly ISingleTransactionProcessor _singleTransactionProcessor;
		private readonly ILogger<BatchTransactionHandler> _logger;
		private readonly ITransactionExceptionHandler _exceptionHandler;
		#endregion

		public ReverseInProgressTransactionHandler(ISingleTransactionProcessor singleTransactionProcessor,
			ITransactionExceptionHandler exceptionHandler, 
			ILogger<BatchTransactionHandler> logger) 
		{
			_singleTransactionProcessor = singleTransactionProcessor;
			_exceptionHandler = exceptionHandler;
			_logger = logger;
		}

		public async Task HandleAsync(ReverseInProgressTransaction toHandle, int retryCount = 0, string exQname = "")
		{
			var batchTransactionHandler = new BatchTransactionHandler(_singleTransactionProcessor, _logger, _exceptionHandler);
			await batchTransactionHandler.HandleAsync(toHandle, retryCount);
		}


	}
}
