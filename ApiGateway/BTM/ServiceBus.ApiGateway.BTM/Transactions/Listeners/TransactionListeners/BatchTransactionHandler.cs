using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners
{
    public class BatchTransactionHandler : IBatchTransactionHandler
    {
        #region properties & constructors
        private readonly ISingleTransactionProcessor _singleTransactionProcessor;
        private readonly ILogger<BatchTransactionHandler> _logger;
        private readonly ITransactionExceptionHandler _exceptionHandler;
        private readonly Stopwatch stopWatch;
        private readonly string _exQname;

        public BatchTransactionHandler(ISingleTransactionProcessor singleTransactionProcessor,
            ILogger<BatchTransactionHandler> logger, ITransactionExceptionHandler transactionExceptionHandler, string exQname = "")
        {
            _singleTransactionProcessor = singleTransactionProcessor;
            _logger = logger;
            _exceptionHandler = transactionExceptionHandler;
            stopWatch = new Stopwatch();
            _exQname = string.IsNullOrEmpty(exQname) ? ActiveMqQueueName.BtmException.ToString() : exQname;
        }
        #endregion

        public async Task HandleAsync(BatchTransaction batchTransaction, int retryCount = 0)
        {
            stopWatch.Restart();
            stopWatch.Start();
            if (IsProcessComplete(batchTransaction))
            {
                batchTransaction.IsProcessCompleted = true;
                return;
            }

            _logger.LogDebug($"Proc of Batch Trx with reqId: {batchTransaction.RequestId} started.");

            for (var i = 0; i < batchTransaction.ToProcess.Count; i++)
            {
                try
                {
					await _singleTransactionProcessor.Process(batchTransaction.ToProcess[i]);
                }
                catch (Exception ex)
                {
                    if (!(ex.InnerException is NullReferenceException))
                        _logger.LogError(ex, $@"Cid: {batchTransaction.NMSCorrelationID}, index: {i}.");

                    await _exceptionHandler.ReQueueFailedProccessAsync(batchTransaction, i, _exQname);
                    return;
                }

                _logger.LogDebug($"item of Trx with reqId: {batchTransaction.RequestId} TransactionId: {batchTransaction.ToProcess[i].DomainTransaction.TransactionId} processed in: {stopWatch.ElapsedMilliseconds} ms.");
                stopWatch.Restart();
            }

            batchTransaction.IsProcessCompleted = true;
            _logger.LogDebug($"Proc of Batch Trx with reqId: {batchTransaction.RequestId} finished.");
            stopWatch.Stop();
        }

        private bool IsProcessComplete(BatchTransaction batchTransaction)
        {
            var hasAnyTransaction = batchTransaction.ToProcess != null && batchTransaction.ToProcess.Any();
            if (hasAnyTransaction)
                return false;

            _logger.LogDebug($"Recived Batch Trx with no item to process with reqId: { batchTransaction.RequestId}");
            return true;
        }
    }
}
